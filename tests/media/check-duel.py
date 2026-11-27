"""Verify the fixed neon-duel take from real decoded pixels and samples; stdout is the job report."""

import json
import math
import subprocess
import sys
import wave
from array import array
from pathlib import Path

FPS, RATE, COUNT = 60, 48000, 99
# Independent expectations: first visible frame is the ceiling of the authored event time.
CONTACTS = (("ground", 0.99845805, 683, 590), ("block", 1.30031746, 733, 526))


def Require(condition, message):
    if not condition:
        raise ValueError(message)


def ReadPCM(path):
    """Read a mono PCM16 stem without silently resampling a wrong fixture."""
    with wave.open(str(path), "rb") as src:
        Require((src.getframerate(), src.getsampwidth(), src.getnchannels(), src.getnframes()) ==
                (RATE, 2, 1, COUNT * RATE // FPS), f"Unexpected WAV format: {path}")
        return array("h", src.readframes(src.getnframes()))


def SampleFrames(ffmpeg, inputs, indices):
    """Sample full-frame RGB at quarter scale for area measurements (no GUI or third-party packages)."""
    select = "+".join(f"eq(n,{i})" for i in indices)
    pixels = subprocess.check_output([ffmpeg, "-nostdin", "-v", "error", "-xerror", *inputs, "-an", "-vf",
                                      f"select='{select}',scale=320:180:flags=area,format=rgb24", "-fps_mode",
                                      "passthrough", "-f", "rawvideo", "-"])
    stride = 320 * 180 * 3
    Require(len(pixels) == len(indices) * stride, "Missing decoded picture(s)")
    return {n: pixels[i * stride:(i + 1) * stride] for i, n in enumerate(indices)}


def Region(rgb, left, top, width, height):
    """Box in the original 1280 x 720 stage coordinates."""
    for y in range(top // 4, (top + height) // 4):
        for x in range(left // 4, (left + width) // 4):
            i = (320 * y + x) * 3
            yield rgb[i], rgb[i + 1], rgb[i + 2]


def Flash(rgb, x, y):
    values = [min(pixel) for pixel in Region(rgb, x - 20, y - 16, 40, 32)]
    return sum(values) / len(values)


def FindOnset(pcm, music, anchor):
    """First 1 ms RMS window above -29 dBFS after subtracting the authored music bed."""
    step = RATE // 1000
    for i in range(round((anchor - 0.04) * RATE), round((anchor + 0.04) * RATE), step):
        energy = sum((pcm[j] - 0.62 * music[j]) ** 2 for j in range(i, i + step)) / step
        if energy > (32768 * 10 ** (-29 / 20)) ** 2:
            return (i + step / 2) / RATE
    raise ValueError(f"No contact transient near {anchor:.6f} s")


def Verify(ffmpeg, film, mixPath, musicPath):
    probe = ffmpeg.with_name("ffprobe.exe")
    streams = json.loads(subprocess.check_output([probe, "-v", "error", "-count_frames", "-show_streams",
                                                  "-of", "json", film]))["streams"]
    Require(len(streams) == 2, "Expected exactly two streams")
    video, audio = streams
    Require((video["codec_name"], video["width"], video["height"], video["avg_frame_rate"], video["nb_read_frames"],
             video["pix_fmt"]) == ("h264", 1280, 720, "60/1", "99", "yuv420p"), "Wrong picture format")
    Require((audio["codec_name"], audio["sample_rate"], audio["channels"]) == ("aac", "48000", 1), "Wrong audio format")
    Require(all(float(s["start_time"]) == 0 and float(s["duration"]) == COUNT / FPS for s in streams), "Wrong stream interval")
    subprocess.run([ffmpeg, "-nostdin", "-v", "error", "-xerror", "-i", film, "-map", "0:v:0", "-map", "0:a:0", "-f", "null", "-"], check=True)
    frames = json.loads(subprocess.check_output([probe, "-v", "error", "-select_streams", "v:0", "-show_frames",
        "-show_entries", "frame=best_effort_timestamp_time", "-of", "json", film]))["frames"]
    times = [float(f["best_effort_timestamp_time"]) for f in frames]
    Require(len(times) == COUNT and all(abs(t - i / FPS) < 1e-6 for i, t in enumerate(times)), "Irregular picture timestamps")

    hits = [math.ceil(t * FPS) for _, t, _, _ in CONTACTS]
    hitFrames = sorted(i for n in hits for i in (n - 1, n))
    source = SampleFrames(ffmpeg, ["-framerate", str(FPS), "-i", mixPath.parent / "f%03d.png"], hitFrames)
    decoded = SampleFrames(ffmpeg, ["-i", film], sorted([0, 42, 98, *hitFrames]))
    # The cyan blade moves up into the jump box; the red blade leaves its high guard and enters the late swing box.
    def CyanCount(n):
        return sum(g > r + 55 and min(g, b) > 135 for r, g, b in Region(decoded[n], 390, 120, 150, 235))

    def RedCount(n, region):
        return sum(r > max(g + 70, b + 60, 145) for r, g, b in Region(decoded[n], *region))

    Require(CyanCount(42) - CyanCount(0) > 80, "Cyan jump absent")
    for before, after, area in ((98, 0, (655, 305, 145, 120)), (0, 98, (575, 445, 160, 105))):
        Require(RedCount(after, area) - RedCount(before, area) > 80, "Red guard / counter swing absent")

    music, mix = ReadPCM(musicPath), ReadPCM(mixPath)
    audioPCM = array("h", subprocess.check_output([ffmpeg, "-nostdin", "-v", "error", "-xerror", "-i", film, "-vn",
                                                  "-t", str(COUNT / FPS), "-f", "s16le", "-"]))
    Require(len(audioPCM) == len(music), "Wrong playable PCM length")
    rms = math.sqrt(sum(s * s for s in audioPCM) / len(audioPCM)) / 32768
    Require(rms > 0.02, "Silent or near-silent soundtrack")
    measurements = {}
    for (name, anchor, x, y), n in zip(CONTACTS, hits):
        before, after = (Flash(source[i], x, y) for i in (n - 1, n))
        Require(after - before > 16, f"No rendered {name} flash at frame {n}: {before:.1f} -> {after:.1f}")
        Require(Flash(decoded[n - 1], x, y) < (before + after) / 2 < Flash(decoded[n], x, y), f"Missing / shifted decoded {name} flash")
        mixTime, decodedTime = FindOnset(mix, music, anchor), FindOnset(audioPCM, music, anchor)
        residual = (decodedTime - times[n]) - (mixTime - n / FPS)
        Require(abs(mixTime - anchor) <= 0.020 and abs(residual) <= 1 / FPS, f"{name} sound or mux timing out of bounds")
        measurements[name] = {"anchor_s": anchor, "frame_zero_based": n, "render_s": n / FPS, "video_dec_s": times[n],
                              "mix_s": mixTime, "audio_dec_s": decodedTime, "sound_error_ms": round(1000 * (mixTime - anchor), 3),
                              "mux_residual_ms": round(1000 * residual, 3)}
    return {"revision": "neon-duel-r1", "width": video["width"], "height": video["height"], "fps": FPS, "frames": len(times),
            "duration_s": COUNT / FPS, "video": video["codec_name"], "audio": audio["codec_name"], "audio_hz": RATE, "channels": 1,
            "audio_rms": round(rms, 5), "contacts": measurements}


if __name__ == "__main__":
    print(json.dumps(Verify(*map(Path, sys.argv[1:])), indent=2))
