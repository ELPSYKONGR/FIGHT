# Entry point for the project's portable toolchain, launched via fight.cmd.
param([ValidateSet('setup', 'doctor', 'build', 'test', 'run', 'editor', 'media', 'duel', 'duel-film', 'workbench')][string]$command = 'test', [string]$reviewDirectory)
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
$duelScene = 'res://samples/neon-duel/NeonDuel.tscn'
$reviewScene = 'res://workbench/MotionWorkbench.tscn'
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
            $duelOutput = @(InvokeTool $godot @('--headless', '--path', $desktop, '--log-file', "$scratch/duel-headless.log", '--quit-after', '4', $duelScene))
            if ('DUEL_READY revision=neon-duel-r1' -notin $duelOutput -or (Select-String -Path "$scratch/duel-headless.log" -Pattern '(?i)ERROR:|EXCEPTION:'))
            {
                throw 'The duel scene or its music stem did not load cleanly.'
            }
            Write-Host 'DUEL_PREVIEW_OK'
            $smokeDir = Join-Path $scratch ('workbench-tests\' + [guid]::NewGuid().ToString('N'))
            [void][IO.Directory]::CreateDirectory($smokeDir)
            foreach ($check in @('WRITE', 'REOPEN'))
            {
                $log = Join-Path $smokeDir "$check.log"
                $output = @(InvokeTool $godot @('--headless', '--path', $desktop, '--log-file', $log, '--quit-after', '600', '--script', "$repoRoot/tests/desktop/workbench-flow.gd", '--', '--review-dir', $smokeDir))
                if ("WORKBENCH_${check}_OK" -notin $output -or "MOTION_WORKBENCH_READY neon-duel-r1 clips=6 dir=$smokeDir" -notin $output -or (Select-String -LiteralPath $log -Pattern '(?i)ERROR:|EXCEPTION:'))
                {
                    throw "Motion workbench $check failed: $log"
                }
            }
            Write-Host 'MOTION_WORKBENCH_OK'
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
        'duel'
        {
            InvokeTool $godot @('--path', $desktop, '--resolution', '1280x720', $duelScene)
        }
        'duel-film'
        {
            & (Join-Path $PSScriptRoot 'duel-film.ps1')
        }
        'workbench'
        {
            if (!$reviewDirectory)
            {
                $reviewDirectory = Join-Path $repoRoot 'docs\motion-reviews'
            }
            $reviewDirectory = [IO.Path]::GetFullPath($reviewDirectory)
            AssertProjectPath $reviewDirectory
            InvokeTool $godot @('--path', $desktop, '--resolution', '1280x720', $reviewScene, '--', '--review-dir', $reviewDirectory)
        }
    }
}
finally
{
    Pop-Location
}
