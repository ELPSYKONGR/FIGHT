param([switch]$capture)
$source = @(Get-ChildItem -LiteralPath (Join-Path $repoRoot 'reference/mov') -File -Filter '*BV1Ny4y147J2.mp4')
if ($source.Count -ne 1)
{
    throw 'Missing or ambiguous Sparky reference.'
}
$sha = [Security.Cryptography.SHA256]::Create()
$stream = [IO.File]::OpenRead($source[0].FullName)
try
{
    $hash = [BitConverter]::ToString($sha.ComputeHash($stream)).Replace('-', '')
}
finally
{
    $stream.Dispose()
    $sha.Dispose()
}
if ($hash -ne '70CCA2D293B60510C296B967B4E964D8910F78927A9E93CC1999D114112BCA6A')
{
    throw 'Expected the 48 FPS reference/mov/*BV1Ny4y147J2.mp4 used for the annotated frame range.'
}
$mode = 'preview'
$target = 'preview'
if ($capture)
{
    $mode = 'capture'
    $target = Get-Date -Format 'yyyyMMdd-HHmmss-fff'
}
$folder = Join-Path $scratch "solo-motion/sparky/$target"
AssertProjectPath $folder
[void][IO.Directory]::CreateDirectory($folder)
$ffmpeg = GetToolPath 'ffmpeg'
Write-Host "SPARKY_OUTPUT $folder"
InvokeTool $ffmpeg @('-nostdin', '-v', 'error', '-y', '-i', $source[0].FullName, '-an', '-vf',
    'trim=start_frame=1236:end_frame=1286,crop=768:432:338:146', '-fps_mode', 'passthrough', '-start_number', '0', "$folder/ref%02d.png")
$scene = @('--path', $desktop, '--resolution', '1600x800', '--log-file', "$folder/scene.log", '--audio-driver', 'Dummy')
if ($capture)
{
    $scene += '--disable-vsync'
}
InvokeTool $godot ($scene + @('res://experiments/solo-motion/SparkyStudyScene.tscn', '--', $folder, $mode))
if (!$capture)
{
    return
}
InvokeTool $ffmpeg @('-nostdin', '-v', 'error', '-framerate', '48', '-i', "$folder/pair%03d.png", '-c:v', 'libx264',
    '-crf', '15', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', "$folder/compare.mp4")
$probe = Join-Path (Split-Path $ffmpeg) 'ffprobe.exe'
$info = InvokeTool $probe @('-v', 'error', '-count_frames', '-show_entries', 'stream=width,height,r_frame_rate,nb_read_frames', '-of', 'json', "$folder/compare.mp4") | Out-String
$video = ($info | ConvertFrom-Json).streams[0]
if ($video.width -ne 1600 -or $video.height -ne 800 -or $video.r_frame_rate -ne '48/1' -or [int]$video.nb_read_frames -ne 500)
{
    throw "Unexpected video stream: $info"
}
Write-Host "SPARKY_MEDIA_OK $info"
