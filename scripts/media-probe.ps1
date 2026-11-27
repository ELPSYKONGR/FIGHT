# Called after the build by "fight.cmd media". Use real GPU frames, not --headless.
$sampleDir = Join-Path $scratch ('media-probe/' + (Get-Date -Format 'yyyyMMdd-HHmmss-fff'))
AssertProjectPath $sampleDir
[void](New-Item -ItemType Directory -Path $sampleDir)
$avi = Join-Path $sampleDir 'stage.avi'
$mp4 = Join-Path $sampleDir 'stage.mp4'
$preview = Join-Path $sampleDir 'stage.png'
$ffmpeg = GetToolPath 'ffmpeg'
$ffprobe = Join-Path (Split-Path $ffmpeg) 'ffprobe.exe'

InvokeTool $godot @('--path', $desktop, '--log-file', "$sampleDir/godot.log", '--audio-driver', 'Dummy', '--fixed-fps', '12', '--quit-after', '12', '--write-movie', $avi)
InvokeTool $ffmpeg @('-nostdin', '-v', 'error', '-i', $avi, '-map', '0:v:0', '-map', '0:a:0', '-c:v', 'libx264', '-crf', '18', '-preset', 'veryfast', '-pix_fmt', 'yuv420p', '-c:a', 'aac', '-movflags', '+faststart', $mp4)
$report = InvokeTool $ffprobe @('-v', 'error', '-count_frames', '-show_entries', 'stream=codec_name,codec_type,width,height,r_frame_rate,nb_read_frames,sample_rate,duration', '-of', 'json', $mp4) | Out-String
[IO.File]::WriteAllText("$sampleDir/streams.json", $report)
$streams = ($report | ConvertFrom-Json).streams
$video = $streams | Where-Object codec_type -eq 'video'
$audio = $streams | Where-Object codec_type -eq 'audio'
if ($video.codec_name -ne 'h264' -or $video.width -ne 480 -or $video.height -ne 270 -or
    $video.r_frame_rate -ne '12/1' -or $video.nb_read_frames -ne '12' -or
    $audio.codec_name -ne 'aac' -or [int]$audio.nb_read_frames -le 0)
{
    throw "Unexpected probe streams: $report"
}
InvokeTool $ffmpeg @('-nostdin', '-v', 'error', '-xerror', '-i', $mp4, '-map', '0:v:0', '-map', '0:a:0', '-f', 'null', '-')
InvokeTool $ffmpeg @('-nostdin', '-v', 'error', '-i', $mp4, '-frames:v', '1', $preview)

# A valid black or splash-only movie must not pass. Sample the decoded fixture, not the source.
Add-Type -AssemblyName System.Drawing
$bitmap = [Drawing.Bitmap]::new($preview)
try
{
    foreach ($point in @([Drawing.Point]::new(92, 149), [Drawing.Point]::new(222, 94), [Drawing.Point]::new(370, 159)))
    {
        $pixel = $bitmap.GetPixel($point.X, $point.Y)
        if ($pixel.G -lt 150 -or $pixel.G -lt ($pixel.B + 35))
        {
            throw "Missing probe marker at $point in $preview"
        }
    }
}
finally
{
    $bitmap.Dispose()
}
Write-Host "MEDIA_SMOKE_OK: 480x270, 12 frames / 12 FPS, H.264 + AAC; $mp4"
