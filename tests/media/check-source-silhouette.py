"""Check captured red silhouettes for detached body parts, using decoded pixels rather than pose labels."""
import json
from pathlib import Path
import subprocess
import sys


def Check(ffmpeg, folder):
    """Require one substantial connected component in every actual Godot frame."""
    width, height = 768, 448
    count = 0
    failures = []
    command = [ffmpeg, "-v", "error", "-i", str(folder / "frame-%03d.png"), "-pix_fmt", "rgb24", "-f", "rawvideo", "-"]
    with subprocess.Popen(command, stdout=subprocess.PIPE) as process:
        while rgb := process.stdout.read(width * height * 3):
            if len(rgb) != width * height * 3:
                raise ValueError("Incomplete captured picture")
            # Exact opaque design ink excludes isolated red saber-glow pixels.
            ink = {i for i in range(width * height)
                   if rgb[i*3:i*3+3] == b'\xdc\x11\x00'}
            areas = []
            while ink:
                pending = [ink.pop()]
                area = 0
                while pending:
                    pixel = pending.pop()
                    area += 1
                    for neighbor in (pixel-1, pixel+1, pixel-width, pixel+width):
                        if neighbor in ink:
                            ink.remove(neighbor)
                            pending.append(neighbor)
                if area >= 8:
                    areas.append(area)
            if len(areas) != 1:
                failures.append(dict(frame=count, areas=sorted(areas, reverse=True)))
            count += 1
        if process.wait():
            raise ValueError("Unable to decode captured pictures")
    report = dict(frames=count, detached_frames=failures)
    (folder / "silhouette-check.json").write_text(json.dumps(report, indent=2), encoding="utf-8")
    if count != 97 or failures:
        raise ValueError(f"Silhouette disconnected in {len(failures)}/{count} frames; see silhouette-check.json")
    print(f"SOURCE_SILHOUETTE_OK frames={count}")


if __name__ == "__main__":
    Check(sys.argv[1], Path(sys.argv[2]))
