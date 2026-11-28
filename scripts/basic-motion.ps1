param([ValidateSet('preview', 'check', 'export')][string]$Command = 'preview')
. (Join-Path $PSScriptRoot 'environment.ps1')

$desktop = Join-Path $repoRoot 'src/desktop'
$scene = 'res://samples/basic-motion/BasicMotion.tscn'
$godot = GetToolPath 'godot'
InvokeTool (GetToolPath 'dotnet') @('build', "$desktop/FlashManFight.Desktop.csproj", '--disable-build-servers', '--nologo')
if ($Command -eq 'preview')
{
    InvokeTool $godot @('--path', $desktop, '--resolution', '768x448', $scene)
    return
}

$checkOutput = @(InvokeTool $godot @('--headless', '--path', $desktop, $scene, '--', 'check'))
$checkOutput | Write-Output
if (-not ($checkOutput -like 'BASIC_CHECK_OK *'))
{
    throw 'Godot did not report a successful BasicMotion check.'
}
if ($Command -ne 'export')
{
    return
}

$ffmpeg = GetToolPath 'ffmpeg'
$out = Join-Path $repoRoot 'docs/motion-design/basic'
$work = Join-Path $scratch ('basic-motion/' + [Guid]::NewGuid().ToString('N'))
$groups = [ordered]@{
    move = @('step', 'run', 'backstep', 'turn', 'run-to-slash')
    attack = @('slash', 'reverse', 'rise', 'down', 'quick-route', 'heavy-route')
}
foreach ($group in $groups.Keys)
{
    foreach ($take in $groups[$group])
    {
        $frames = Join-Path $work $take
        [void][IO.Directory]::CreateDirectory($frames)
        $capture = @(InvokeTool $godot @('--path', $desktop, '--resolution', '768x448', '--disable-vsync', $scene, '--', 'capture', $take, $frames))
        if ("BASIC_CAPTURE_OK $take" -notin $capture)
        {
            throw "Godot did not finish capturing $take. $capture"
        }
        $input = Join-Path $frames 'frame-%03d.png'
        $target = Join-Path (Join-Path $out $group) $take
        InvokeTool $ffmpeg @('-v', 'error', '-y', '-framerate', '60', '-i', $input, '-c:v', 'libx264', '-crf', '16',
            '-pix_fmt', 'yuv420p', '-movflags', '+faststart', "$target.mp4")
        if ($take -in @('quick-route', 'heavy-route'))
        {
            $palette = 'setpts=2*PTS,fps=30,scale=640:-1:flags=lanczos,split[a][b];[a]palettegen[p];[b][p]paletteuse=dither=bayer:bayer_scale=4'
            InvokeTool $ffmpeg @('-v', 'error', '-y', '-framerate', '60', '-i', $input, '-vf', $palette, '-loop', '0', "$target-half-speed.gif")
        }
        Write-Host "BASIC_MEDIA_OK $group/$take"
    }
}
Write-Host "BASIC_FRAMES_DIR=$work"
