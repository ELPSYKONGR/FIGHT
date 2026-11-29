param([ValidateSet('preview', 'check', 'export')][string]$Command = 'preview', [Parameter(Mandatory = $true)][string]$Source)
. (Join-Path $PSScriptRoot 'environment.ps1')
$sourcePath = [IO.Path]::GetFullPath($Source)
AssertProjectPath $sourcePath
if (!(Test-Path -LiteralPath $sourcePath -PathType Leaf))
{
    throw "Missing sampled source data: $sourcePath"
}
$desktop = Join-Path $repoRoot 'src/desktop'
$scene = 'res://samples/source-motion/SourceMotionStudy.tscn'
$godot = GetToolPath 'godot'
InvokeTool (GetToolPath 'dotnet') @('build', "$desktop/FlashManFight.Desktop.csproj", '--disable-build-servers', '--nologo')
$result = @(InvokeTool $godot @('--headless', '--path', $desktop, $scene, '--', 'check', $sourcePath))
if (-not ($result -like 'SOURCE_DESIGN_CHECK_OK *'))
{
    throw 'Source design constraints failed.'
}
if ($Command -eq 'check')
{
    $result | Write-Output
    return
}
if ($Command -eq 'preview')
{
    InvokeTool $godot @('--path', $desktop, '--resolution', '768x448', $scene, '--', 'preview', $sourcePath)
    return
}
$output = Join-Path $scratch ('source-motion/' + [Guid]::NewGuid().ToString('N'))
[void][IO.Directory]::CreateDirectory($output)
$captureLog = Join-Path $output 'godot.log'
$result = @(InvokeTool $godot @('--path', $desktop, '--resolution', '768x448', '--disable-vsync', '--log-file', $captureLog, $scene, '--', 'capture', $sourcePath, $output))
if ('SOURCE_CAPTURE_OK frames=97' -notin $result -or (Select-String -LiteralPath $captureLog -Pattern 'ERROR:|EXCEPTION:' -CaseSensitive:$false))
{
    throw 'Source frame capture failed.'
}
$ffmpeg = GetToolPath 'ffmpeg'
InvokeTool (GetToolPath 'python') @('-I', '-X', 'utf8', '-B', "$repoRoot/tests/media/check-source-silhouette.py", $ffmpeg, $output)
foreach ($clip in @(@('full', 0, 96), @('prepare', 0, 30), @('attack', 30, 44), @('recover', 44, 96)))
{
    $name, $first, $end = $clip
    $filter = "trim=start_frame=${first}:end_frame=${end},setpts=PTS-STARTPTS"
    $temporary = Join-Path $output "$name.partial.mp4"
    InvokeTool $ffmpeg @('-v', 'error', '-y', '-framerate', '60', '-i', "$output/frame-%03d.png", '-vf', $filter,
        '-c:v', 'libx264', '-crf', '16', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', $temporary)
    InvokeTool $ffmpeg @('-v', 'error', '-i', $temporary, '-f', 'null', '-')
    Move-Item -LiteralPath $temporary -Destination (Join-Path $output "$name.mp4")
}
Write-Host "SOURCE_MEDIA_OK $output"
