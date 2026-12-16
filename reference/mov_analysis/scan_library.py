"""按 BV 去重、限量分层抽样；仅使用标准库和工程便携 FFmpeg。"""
import argparse
import array
import concurrent.futures
import csv
import hashlib
import json
import math
import os
from pathlib import Path
import re
import statistics
import subprocess
import sys
import time

BASE = Path(__file__).resolve().parent
ROOT = BASE.parents[1]
SAMPLE_FPS = 8
WIDTH, HEIGHT = 64, 36


def Run(arguments, timeout=90):
    result = subprocess.run([str(x) for x in arguments], capture_output=True, timeout=timeout)
    if result.returncode:
        raise RuntimeError(result.stderr.decode('utf-8', errors='replace')[-4000:])
    return result.stdout


def WriteJSON(path, value):
    temporary = path.with_suffix('.tmp')
    temporary.write_text(json.dumps(value, ensure_ascii=False, indent=2), encoding='utf-8')
    temporary.replace(path)


def Quantile(values, fraction):
    return sorted(values)[min(len(values) - 1, int((len(values) - 1) * fraction))] if values else 0


def Windows(duration):
    if duration <= 90:
        return [(0, duration)]
    count = min(10, max(2, math.ceil(duration / 25)))
    length = min(8, duration / count)
    return [(round(duration * (i + .5) / count - length / 2, 3), length) for i in range(count)]


def Peaks(points, valueKey, separation=3, limit=2):
    selected = []
    for point in sorted(points, key=lambda p: p[valueKey], reverse=True):
        if all(abs(point['time_s'] - p['time_s']) >= separation for p in selected):
            selected.append(point)
        if len(selected) == limit:
            break
    return sorted(selected, key=lambda p: p['time_s'])


def ScanVideo(ffmpeg, path, start, length):
    raw = Run([ffmpeg, '-v', 'error', '-threads', '1', '-ss', start, '-i', path,
               '-t', length, '-an', '-vf', f'fps={SAMPLE_FPS},scale={WIDTH}:{HEIGHT}',
               '-pix_fmt', 'gray', '-f', 'rawvideo', 'pipe:1'])
    size = WIDTH * HEIGHT
    frames = [raw[i:i + size] for i in range(0, len(raw) - size + 1, size)]
    series, cuts = [], []
    previous = None
    previousHist = None
    for index, frame in enumerate(frames):
        histogram = [0] * 16
        for pixel in frame:
            histogram[pixel // 16] += 1
        if previous is not None:
            difference = sum(abs(a - b) for a, b in zip(frame, previous)) / (size * 255)
            histogramDifference = sum(abs(a - b) for a, b in zip(histogram, previousHist)) / (size * 2)
            point = {'time_s': round(start + index / SAMPLE_FPS, 4),
                     'difference': round(difference, 6), 'histogram_change': round(histogramDifference, 6)}
            series.append(point)
            if difference > .11 and histogramDifference > .16:
                if not cuts or point['time_s'] - cuts[-1] >= .25:
                    cuts.append(point['time_s'])
        previous, previousHist = frame, histogram
    # 两秒滚动能量；禁止把跨抽样空隙的帧差计入运动。
    energy = []
    for index in range(0, max(0, len(series) - 15), 4):
        segment = series[index:index + 16]
        energy.append({'time_s': segment[0]['time_s'],
                       'energy': round(statistics.mean(p['difference'] for p in segment), 6),
                       'end_s': segment[-1]['time_s']})
    return series, cuts, energy, len(frames)


def ScanAudio(ffmpeg, path, start, length):
    raw = Run([ffmpeg, '-v', 'error', '-threads', '1', '-ss', start, '-i', path,
               '-t', length, '-vn', '-ac', '1', '-ar', '8000', '-f', 's16le', 'pipe:1'])
    samples = array.array('h')
    samples.frombytes(raw)
    if sys.byteorder != 'little':
        samples.byteswap()
    points = []
    lowState = 0
    highState = 0
    for offset in range(0, len(samples) - 79, 80):
        total, low, high = 0, 0, 0
        for sample in samples[offset:offset + 80]:
            value = sample / 32768
            lowState += .1314 * (value - lowState)
            highState += .7567 * (value - highState)
            total += value * value
            low += lowState * lowState
            high += (value - highState) ** 2
        points.append({'time_s': round(start + offset / 8000, 4),
                       'rms': round(math.sqrt(total / 80), 6),
                       'low_rms': round(math.sqrt(low / 80), 6),
                       'high_rms': round(math.sqrt(high / 80), 6)})
    events = []
    threshold = Quantile([p['rms'] for p in points], .8)
    for index in range(2, len(points) - 2):
        point = points[index]
        baseline = statistics.mean(p['rms'] for p in points[max(0, index - 8):index])
        if (point['rms'] > max(.015, threshold) and point['rms'] > 1.35 * max(.001, baseline)
                and point['rms'] >= max(p['rms'] for p in points[index - 2:index + 3])
                and (not events or point['time_s'] - events[-1]['time_s'] >= .08)):
            events.append(point)
    accents = []
    for index in range(0, max(0, len(points) - 99), 25):
        segment = points[index:index + 100]
        accents.append({'time_s': segment[0]['time_s'], 'end_s': segment[-1]['time_s'],
                        'energy': round(statistics.mean(p['rms'] for p in segment), 6)})
    return events, accents, len(samples) / 8000


def Scan(item, ffmpeg, ffprobe):
    bv, paths = item
    path = sorted(paths, key=lambda p: (len(p.parts), str(p)))[0]
    probe = json.loads(Run([ffprobe, '-v', 'error', '-show_streams', '-show_format', '-of', 'json', path]))
    video = next(s for s in probe['streams'] if s['codec_type'] == 'video')
    hasAudio = any(s['codec_type'] == 'audio' for s in probe['streams'])
    duration = float(probe['format']['duration'])
    nominal = video['r_frame_rate']
    average = video['avg_frame_rate']
    series, cuts, energies, events, accents = [], [], [], [], []
    frameCount, audioSeconds = 0, 0
    windows = Windows(duration)
    for start, length in windows:
        values, candidates, energy, count = ScanVideo(ffmpeg, path, start, length)
        series.extend(values)
        cuts.extend(candidates)
        energies.extend(energy)
        frameCount += count
        if hasAudio:
            peaks, loud, seconds = ScanAudio(ffmpeg, path, start, length)
            events.extend(peaks)
            accents.extend(loud)
            audioSeconds += seconds
    sampledSeconds = sum(length for _, length in windows)
    def Ratio(value):
        numerator, denominator = map(int, value.split('/'))
        return numerator / denominator if denominator else None
    result = {'bv': bv, 'path': path.relative_to(ROOT).as_posix(),
              'aliases': [p.relative_to(ROOT).as_posix() for p in paths],
              'duration_s': duration, 'width': video['width'], 'height': video['height'],
              'aspect_ratio': round(video['width'] / video['height'], 5),
              'nominal_fps': Ratio(nominal), 'nominal_fps_fraction': nominal,
              'average_fps': Ratio(average), 'time_base': video['time_base'],
              'start_time_s': float(video.get('start_time', 0)),
              'container_frame_count': video.get('nb_frames'), 'has_audio': hasAudio,
              'sampling': {'windows': [{'start_s': a, 'length_s': b} for a, b in windows],
                           'seconds': round(sampledSeconds, 3), 'coverage': round(sampledSeconds / duration, 5),
                           'decoded_sample_frames': frameCount, 'fps': SAMPLE_FPS, 'size': [WIDTH, HEIGHT]},
              'visual': {'mean_frame_difference': round(statistics.mean(p['difference'] for p in series), 6),
                         'candidate_cut_count': len(cuts),
                         'candidate_cuts_per_sampled_minute': round(len(cuts) * 60 / (len(series) / SAMPLE_FPS), 3),
                         'candidate_cut_times_s': cuts,
                         'high_motion_windows': Peaks(energies, 'energy'), 'series': series},
              'audio': {'sampled_seconds': round(audioSeconds, 3), 'peak_count': len(events),
                        'peaks_per_sampled_second': round(len(events) / audioSeconds, 4) if audioSeconds else None,
                        'strong_accent_windows': Peaks(accents, 'energy'), 'peak_events': events}}
    if len(paths) > 1:
        result['alias_sha256'] = {p.relative_to(ROOT).as_posix(): hashlib.file_digest(p.open('rb'), 'sha256').hexdigest() for p in paths}
    print(f"OK {bv} duration={duration:.2f}s sample={sampledSeconds:.1f}s", flush=True)
    return result


def Main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--workers', type=int, default=2, choices=range(1, 5))
    args = parser.parse_args()
    os.environ['TEMP'] = str(ROOT / '.runtime/tmp')
    os.environ['TMP'] = os.environ['TEMP']
    lock = json.loads((ROOT / 'config/toolchain-lock.json').read_text(encoding='utf-8-sig'))
    ffmpeg = ROOT / '.runtime/tools/ffmpeg' / lock['ffmpeg']['entry']
    ffprobe = ffmpeg.with_name('ffprobe.exe')
    files = {}
    for path in (ROOT / 'reference/mov').rglob('*.mp4'):
        match = re.search(r'BV[0-9A-Za-z]{10}', path.name)
        if not match:
            raise ValueError(f'文件没有 BV 号: {path.name}')
        files.setdefault(match[0], []).append(path)
    with (ROOT / 'reference/mov/_index.csv').open(encoding='utf-8-sig', newline='') as stream:
        rows = list(csv.DictReader(stream))
    if set(files) != {row['BV号'] for row in rows}:
        raise ValueError('索引与实际视频 BV 集合不一致')
    started = time.time()
    (BASE / 'logs').mkdir(exist_ok=True)
    videos, errors = [], []
    with concurrent.futures.ThreadPoolExecutor(max_workers=args.workers) as executor:
        futures = {executor.submit(Scan, item, ffmpeg, ffprobe): item[0] for item in sorted(files.items())}
        for future in concurrent.futures.as_completed(futures):
            try:
                videos.append(future.result())
            except Exception as error:
                errors.append({'bv': futures[future], 'error': str(error)})
            WriteJSON(BASE / 'video_metrics.json', {
                'schema': 'mov-analysis-1', 'index_rows': len(rows), 'unique_bv_count': len(files),
                'elapsed_seconds': round(time.time() - started, 2),
                'method': {'visual': '8fps 64x36 gray; MAD + 16-bin histogram; cut candidates only',
                           'cut_thresholds': {'MAD': .11, 'histogram_L1_half': .16, 'refractory_s': .25},
                           'audio': '8kHz mono PCM; 10ms RMS; >Q80 and >1.35x previous 80ms; 80ms refractory',
                           'audio_bands': 'first-order lowpass ~180Hz; highpass ~1800Hz; not instrument labels',
                           'selection': '<=90s full 8fps sample; otherwise up to ten centered stratified 8s windows; local 2s motion/1s audio maxima; not global climax',
                           'limitations': 'camera/flash/cuts confound motion; no optical flow, true cut count or beat/HitStop detection'},
                'videos': sorted(videos, key=lambda v: v['bv']), 'errors': errors})
    if errors:
        (BASE / 'logs/scan_errors.json').write_text(json.dumps(errors, ensure_ascii=False, indent=2), encoding='utf-8')
        raise SystemExit(1)
    print(f'SCAN_COMPLETE {len(videos)} videos {time.time() - started:.1f}s', flush=True)


if __name__ == '__main__':
    Main()
