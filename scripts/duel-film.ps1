# Fixed horizontal reference take. A unique job keeps earlier successful films intact.
$job = Join-Path $scratch ('neon-duel/' + (Get-Date -Format 'yyyyMMdd-HHmmss-fff'))
$frames = Join-Path $job 'frames'
AssertProjectPath $frames
[void](New-Item -ItemType Directory -Path $frames)
$logFile = Join-Path $job 'godot.log'
$ffmpeg = GetToolPath 'ffmpeg'
$pending = Join-Path $job 'pending.mp4'
InvokeTool $godot @('--path', $desktop, '--resolution', '1280x720', '--audio-driver', 'Dummy', '--fixed-fps', '60', '--quit-after', '110', '--log-file', $logFile, $duelScene, '--', '--capture-to', $frames)
if (!(Select-String -LiteralPath $logFile -SimpleMatch 'DUEL_CAPTURED revision=neon-duel-r1 frames=99') -or
    (Select-String -LiteralPath $logFile -Pattern '(?i)ERROR:|EXCEPTION:') -or @(Get-ChildItem -LiteralPath $frames -Filter 'f*.png').Count -ne 99)
{
    throw "Incomplete scene capture; inspect $logFile"
}
InvokeTool $ffmpeg @('-nostdin', '-v', 'error', '-n', '-framerate', '60', '-i', "$frames/f%03d.png", '-i', "$frames/mix.wav", '-map', '0:v:0', '-map', '1:a:0', '-c:v', 'libx264', '-preset', 'veryfast', '-crf', '17', '-pix_fmt', 'yuv420p', '-c:a', 'aac', '-b:a', '160k', '-movflags', '+faststart', $pending)
$report = InvokeTool (GetToolPath 'python') @('-I', '-X', 'utf8', '-B', 'tests/media/check-duel.py', $ffmpeg, $pending, "$frames/mix.wav", "$desktop/samples/neon-duel/melody.wav") | Out-String
[IO.File]::WriteAllText("$job/verification.json", $report)
InvokeTool $ffmpeg @('-nostdin', '-v', 'error', '-i', $pending, '-vf', "select='eq(n,0)+eq(n,42)+eq(n,60)+eq(n,66)+eq(n,79)+eq(n,98)',scale=480:270,tile=3x2:padding=3:color=black", '-frames:v', '1', '-update', '1', "$job/keyframes.jpg")
$film = Join-Path $job 'neon-duel.mp4'
Move-Item -LiteralPath $pending -Destination $film
Write-Host "DUEL_FILM_OK: $film"
