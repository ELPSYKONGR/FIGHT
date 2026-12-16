# Entry point for the project's portable toolchain, launched via fight.cmd.
param([ValidateSet('setup', 'doctor', 'build', 'test', 'run', 'editor', 'media', 'solo', 'solo-media', 'branch-media', 'sparky', 'sparky-media', 'reversal', 'reversal-media')][string]$command = 'test')
$ErrorActionPreference = 'Stop'
if ($command -eq 'setup')
{
    & (Join-Path $PSScriptRoot 'setup.ps1')
    return
}
. (Join-Path $PSScriptRoot 'environment.ps1')
$dotnet = GetToolPath 'dotnet'
$godot = GetToolPath 'godot'
$desktop = Join-Path $repoRoot 'src/desktop'
if (!(Test-Path -LiteralPath $dotnet))
{
    throw 'Portable SDK not found. Run scripts\fight.cmd setup first.'
}

Push-Location -LiteralPath $repoRoot
try
{
    if ($command -eq 'doctor')
    {
        foreach ($name in @('dotnet', 'godot', 'ffmpeg', 'python'))
        {
            Write-Host ($name + ': ' + (GetToolPath $name))
        }
        InvokeTool $dotnet @('--version')
        InvokeTool $godot @('--version')
        @(InvokeTool (GetToolPath 'ffmpeg') @('-version'))[0]
        @(InvokeTool (Join-Path (Split-Path (GetToolPath 'ffmpeg')) 'ffprobe.exe') @('-version'))[0]
        InvokeTool (GetToolPath 'python') @('-I', '-B', '-c', 'import sys,yaml;print(sys.version, yaml.__version__, yaml.__file__)')
        InvokeTool $dotnet @('nuget', 'locals', 'all', '--list')
        Write-Host "TEMP=$env:TEMP; APPDATA=$env:APPDATA; scratch=$scratch"
        return
    }
    if ($command -eq 'test')
    {
        # Prove the core contract before building anything dependent on Godot.
        InvokeTool $dotnet @('run', '--project', 'tests/core/FlashManFight.Core.Smoke.csproj', '--disable-build-servers')
        foreach ($validator in @('立项/check_docs.py', '立项/AIrules/validate_rules.py'))
        {
            InvokeTool (GetToolPath 'python') @('-I', '-X', 'utf8', '-B', $validator)
        }
    }
    InvokeTool $dotnet @('build', "$desktop/FlashManFight.Desktop.csproj", '--disable-build-servers', '--nologo')
    switch ($command)
    {
        'test'
        {
            # Verify Allman formatting without rewriting the user's source files.
            foreach ($project in @('src/desktop/FlashManFight.Desktop.sln', 'tests/core/FlashManFight.Core.Smoke.csproj'))
            {
                InvokeTool $dotnet @('format', 'whitespace', $project, '--no-restore', '--verify-no-changes')
            }
            $output = @(InvokeTool $godot @('--headless', '--path', $desktop, '--log-file', "$scratch/headless.log", '--quit-after', '3'))
            $output | Write-Output
            if ('STAGE_PROBE_READY ids=M01,M02,M03' -notin $output)
            {
                throw 'Godot exited without running the managed scene.'
            }
            $userDir = @($output -like 'STAGE_USER_DIR=*')
            if ($userDir.Count -ne 1)
            {
                throw 'Missing or ambiguous Godot user data directory.'
            }
            $userPath = [IO.Path]::GetFullPath($userDir[0].Substring('STAGE_USER_DIR='.Length))
            AssertProjectPath $userPath
            if (!$userPath.StartsWith("$env:APPDATA\", [StringComparison]::OrdinalIgnoreCase))
            {
                throw "Godot user data outside the private profile: $userPath"
            }
            Write-Host 'DESKTOP_SMOKE_OK'
            foreach ($sample in @('saber-flow/SaberFlow.tscn', 'saber-flow-v2/SaberFlowV2.tscn'))
            {
                InvokeTool $godot @('--headless', '--path', $desktop, "res://experiments/$sample", '--', 'check')
            }
        }
        'run'
        {
            InvokeTool $godot @('--path', $desktop)
        }
        'editor'
        {
            InvokeTool $godot @('--editor', '--path', $desktop)
        }
        'media'
        {
            & (Join-Path $PSScriptRoot 'media-probe.ps1')
        }
        { $_ -in 'sparky', 'sparky-media' }
        {
            & (Join-Path $PSScriptRoot 'sparky.ps1') -capture:($command -eq 'sparky-media')
        }
        { $_ -in 'solo', 'solo-media', 'branch-media', 'reversal', 'reversal-media' }
        {
            $scene = @('--path', $desktop, '--resolution', '1280x720', 'res://experiments/solo-motion/SoloMotionScene.tscn')
            $sample = 'solo'
            $mode = 'capture'
            $stills = '21,82,121,155,186,239'
            if ($command -eq 'branch-media')
            {
                $sample = 'branches'
                $mode = 'branch-capture'
                $stills = '48,100,134,180,266,410'
            }
            if ($command -like 'reversal*')
            {
                $sample = 'reversal'
                $mode = 'reversal-capture'
                $stills = '0,7,13,18,26,33'
            }
            if ($command -eq 'solo')
            {
                InvokeTool $godot $scene
            }
            elseif ($command -eq 'reversal')
            {
                InvokeTool $godot ($scene + @('--', 'reversal'))
            }
            else
            {
                $outputRoot = 'solo-motion'
                if ($sample -eq 'branches')
                {
                    $outputRoot = 'solo-motion/branches'
                }
                if ($sample -eq 'reversal')
                {
                    $outputRoot = 'solo-motion/reversal'
                }
                $outDir = Join-Path $scratch ($outputRoot + '/' + (Get-Date -Format 'yyyyMMdd-HHmmss-fff'))
                AssertProjectPath $outDir
                [void][IO.Directory]::CreateDirectory($outDir)
                $ffmpeg = GetToolPath 'ffmpeg'
                Write-Host "SOLO_OUTPUT $outDir"
                $movie = Join-Path $outDir "$sample.mp4"
                $select = (($stills.Split(',') | ForEach-Object { "eq(n\,$_)" }) -join '+')
                InvokeTool $godot ($scene + @('--audio-driver', 'Dummy', '--disable-vsync', '--log-file', "$outDir/scene.log", '--', $mode, $outDir))
                InvokeTool $ffmpeg @('-nostdin', '-v', 'error', '-framerate', '60', '-i', "$outDir/f%04d.png", '-c:v', 'libx264', '-crf', '16', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', $movie)
                InvokeTool $ffmpeg @('-nostdin', '-v', 'error', '-xerror', '-i', $movie, '-vf', "select=$select,crop=1280:592:0:0,scale=480:222,tile=3x2:padding=3:color=white", '-frames:v', '1', "$outDir/grid.png")
                $probe = Join-Path (Split-Path $ffmpeg) 'ffprobe.exe'
                $info = InvokeTool $probe @('-v', 'error', '-count_frames', '-show_entries', 'stream=width,height,r_frame_rate,nb_read_frames', '-of', 'json', $movie) | Out-String
                $video = ($info | ConvertFrom-Json).streams[0]
                if ($video.width -ne 1280 -or $video.height -ne 720 -or $video.r_frame_rate -ne '60/1' -or
                    [int]$video.nb_read_frames -ne @(Get-ChildItem -LiteralPath $outDir -Filter 'f*.png').Count)
                {
                    throw "Unexpected video stream: $info"
                }
                Write-Host "SOLO_MEDIA_OK $info"
            }
        }
    }
}
finally
{
    Pop-Location
}
