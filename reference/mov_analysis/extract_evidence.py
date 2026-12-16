"""生成原时间戳接触表与局部逐帧/音频证据；不补帧、不改写源视频。"""
import argparse
import array
import concurrent.futures
import importlib.util
import json
import math
import os
from pathlib import Path
import re
import statistics
import subprocess
import zlib

BASE = Path(__file__).resolve().parent
ROOT = BASE.parents[1]
lock = json.loads((ROOT / 'config/toolchain-lock.json').read_text(encoding='utf-8-sig'))
FFMPEG = ROOT / '.runtime/tools/ffmpeg' / lock['ffmpeg']['entry']
FFPROBE = FFMPEG.with_name('ffprobe.exe')
CORE = ['BV1Ny4y147J2', 'BV1JZ4y1G742', 'BV18v4y1z75U', 'BV1Bf4y157pa',
        'BV1p64y1F7gN', 'BV15t4y1Q75x', 'BV1Y54y1V7j6', 'BV1pP4y1A7Lg',
        'BV1ss411S7x8', 'BV1hY411a7mJ', 'BV19D4y1o7za', 'BV18iAfzCEU2']
EXTRA = ['BV1Wg411G7zV', 'BV1dV41117jb', 'BV1v34y1o72F']


def Run(arguments, timeout=180):
    result = subprocess.run([str(a) for a in arguments], capture_output=True, timeout=timeout)
    if result.returncode:
        raise RuntimeError(result.stderr.decode('utf-8', errors='replace')[-4000:])
    return result


def WriteJSON(path, value):
    path.write_text(json.dumps(value, ensure_ascii=False, indent=2), encoding='utf-8')


def LoadVideos():
    return {v['bv']: v for v in json.loads((BASE / 'video_metrics.json').read_text(encoding='utf-8'))['videos']}


def Sheet(video, start=None, count=16, suffix=''):
    bv = video['bv']
    fps = video['nominal_fps']
    isOverview = start is None
    tag = 'overview' if isOverview else f'{start:09.3f}'.replace('.', 'p')
    output = BASE / f'frames/{bv}_{tag}{suffix}.png'
    args = [FFMPEG, '-hide_banner', '-loglevel', 'info', '-threads', '2']
    if not isOverview:
        args += ['-ss', start, '-copyts']
    args += ['-i', ROOT / video['path'], '-an']
    filters = []
    if isOverview:
        step = max(1, int(video['duration_s'] * fps / count))
        filters += [f"select='not(mod(n,{step}))'"]
    filters += ['showinfo', 'scale=384:216:force_original_aspect_ratio=decrease',
                'pad=384:242:(ow-iw)/2:0:color=0x181818',
                "drawtext=font=Consolas:fontsize=14:fontcolor=white:x=6:y=221:"
                + f"text='t %{{pts\\:hms}} F~%{{eif\\:round(t*{fps:.12f})\\:d}}'",
                f'tile=4x{math.ceil(count / 4)}:nb_frames={count}:padding=2:margin=2:color=0x353535']
    result = Run(args + ['-vf', ','.join(filters), '-frames:v', '1', '-fps_mode', 'passthrough', '-y', output])
    log = result.stderr.decode('utf-8', errors='replace')
    (BASE / f'logs/{output.stem}.log').write_text(log, encoding='utf-8')
    timestamps = [float(t) for t in re.findall(r'\bn:\s*\d+\s+pts:\s*-?\d+\s+pts_time:([\d.e+-]+)', log)][:count]
    if len(timestamps) != count:
        raise ValueError(f'{bv}: 需要 {count} 帧，得到 {len(timestamps)} 帧')
    # 下载文件常将 PTS 量化到毫秒；48fps 的 20/21ms 间隔不表示丢帧。
    tolerance = max(.03, fps * .0011)
    if not isOverview and any(abs((b - a) * fps - 1) > tolerance for a, b in zip(timestamps, timestamps[1:])):
        raise ValueError(f'{bv}: 连续帧 PTS 间隔与标称 FPS 不符')
    manifest = {'bv': bv, 'role': 'primary' if bv in CORE else 'comparison',
                'source': video['path'], 'kind': 'overview' if isOverview else 'consecutive',
                'file': output.relative_to(BASE).as_posix(), 'source_pts_s': timestamps,
                'nominal_frame_indices': [round(t * fps) for t in timestamps],
                'nominal_fps': fps, 'count': count,
                'frame_number_note': 'F~ = round(source PTS * nominal FPS); zero based CFR coordinate, not original drawing number'}
    WriteJSON(output.with_suffix('.json'), manifest)
    print(f'SHEET_OK {output.name} {timestamps[0]:.4f}..{timestamps[-1]:.4f}', flush=True)
    return manifest


def Measure(video, start, duration, name):
    bv, fps = video['bv'], video['nominal_fps']
    source = ROOT / video['path']
    result = Run([FFMPEG, '-v', 'info', '-threads', '1', '-ss', start, '-i', source, '-t', duration,
                  '-an', '-vf', 'showinfo,scale=160:90', '-pix_fmt', 'gray', '-fps_mode', 'passthrough', '-f', 'rawvideo', 'pipe:1'])
    size = 160 * 90
    frames = [result.stdout[i:i + size] for i in range(0, len(result.stdout) - size + 1, size)]
    times = [start + float(t) for t in re.findall(r'\bn:\s*\d+\s+pts:\s*-?\d+\s+pts_time:([\d.e+-]+)', result.stderr.decode('utf-8', errors='replace'))]
    assert len(times) >= len(frames)
    points = []
    for index, frame in enumerate(frames):
        point = {'local_frame': index, 'nominal_frame': round(times[index] * fps),
                 'time_s': round(times[index], 6), 'mean_luma': round(statistics.mean(frame) / 255, 5),
                 'white_fraction': round(sum(v > 235 for v in frame) / size, 5),
                 'black_fraction': round(sum(v < 20 for v in frame) / size, 5)}
        if index:
            point['difference'] = round(sum(abs(a - b) for a, b in zip(frame, frames[index - 1])) / (size * 255), 6)
        points.append(point)
    audio = Run([FFMPEG, '-v', 'error', '-threads', '1', '-ss', start, '-i', source, '-t', duration,
                 '-vn', '-ac', '1', '-ar', '16000', '-f', 's16le', 'pipe:1']).stdout
    samples = array.array('h')
    samples.frombytes(audio)
    audioPoints = []
    for offset in range(0, len(samples) - 79, 80):
        audioPoints.append({'time_s': round(start + offset / 16000, 6),
                            'rms': round(math.sqrt(sum((v / 32768) ** 2 for v in samples[offset:offset + 80]) / 80), 6)})
    output = BASE / f'measurements/{bv}_{name}.json'
    output.parent.mkdir(exist_ok=True)
    value = {'bv': bv, 'source': video['path'], 'requested_start_s': start, 'duration_s': duration,
             'fps': fps, 'frame_metrics': points, 'audio_5ms': audioPoints,
             'note': 'native local frame series; absolute F assumes CFR; no camera compensation, pose tracking or beat classification'}
    WriteJSON(output, value)
    # 同时保存可回听的原声；非整片转码。
    Run([FFMPEG, '-v', 'error', '-ss', start, '-i', source, '-t', duration, '-vn',
         '-ac', '1', '-ar', '16000', '-y', output.with_suffix('.wav')])
    Run([FFMPEG, '-v', 'error', '-i', output.with_suffix('.wav'), '-lavfi',
         'showspectrumpic=s=1200x320:legend=1:scale=log:fscale=log', '-frames:v', '1',
         '-y', output.with_name(output.stem + '_spectrum.png')])
    return value


def Verify():
    metrics = json.loads((BASE / 'video_metrics.json').read_text(encoding='utf-8'))
    sheets = [json.loads(p.read_text(encoding='utf-8')) for p in (BASE / 'frames').glob('*.json')]
    assert metrics['index_rows'] == 36 and len(metrics['videos']) == 34 and not metrics['errors']
    for sheet in sheets:
        path = BASE / sheet['file']
        assert path.read_bytes()[:8] == b'\x89PNG\r\n\x1a\n'
        assert len(sheet['source_pts_s']) == sheet['count']
        assert all(b > a for a, b in zip(sheet['source_pts_s'], sheet['source_pts_s'][1:]))
    for bv in CORE:
        assert any(s['bv'] == bv and s['kind'] == 'consecutive' for s in sheets), bv
    value = {'video_count': len(metrics['videos']), 'index_rows': metrics['index_rows'],
             'primary_count': len(CORE), 'comparison_count': len(EXTRA), 'sheet_count': len(sheets),
             'consecutive_count': sum(s['kind'] == 'consecutive' for s in sheets),
             'primary_with_consecutive': len(CORE), 'status': 'PASS'}
    WriteJSON(BASE / 'validation.json', value)
    print(json.dumps(value), flush=True)


def Main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('action', choices=['overview', 'sequence', 'measure', 'verify', 'batch'])
    parser.add_argument('--bv')
    parser.add_argument('--start', type=float)
    parser.add_argument('--duration', type=float, default=4)
    parser.add_argument('--count', type=int, default=16, choices=[12, 16, 20, 24, 32])
    parser.add_argument('--name', default='detail')
    args = parser.parse_args()
    (BASE / 'frames').mkdir(exist_ok=True)
    (BASE / 'logs').mkdir(exist_ok=True)
    videos = LoadVideos()
    if args.action == 'verify':
        Verify()
    elif args.action == 'overview':
        with concurrent.futures.ThreadPoolExecutor(max_workers=2) as executor:
            list(executor.map(lambda bv: Sheet(videos[bv], count=20), CORE + EXTRA))
    elif args.action == 'batch':
        plan = json.loads((BASE / 'selections.json').read_text(encoding='utf-8'))
        def Extract(selection):
            video = videos[selection['bv']]
            for start in selection['starts_s']:
                Sheet(video, start, selection.get('count', 16))
            if 'measure_start_s' in selection:
                Measure(video, selection['measure_start_s'], selection.get('measure_duration_s', 4), 'detail')
        with concurrent.futures.ThreadPoolExecutor(max_workers=2) as executor:
            list(executor.map(Extract, plan))
    elif args.action == 'sequence':
        if args.bv not in videos or args.start is None or args.start < 0:
            parser.error('sequence 需要有效的 --bv 和非负 --start')
        Sheet(videos[args.bv], args.start, args.count)
    else:
        if args.bv not in videos or args.start is None or args.start < 0 or not 0 < args.duration <= 30:
            parser.error('measure 需要有效的 --bv、--start，且 duration 在 (0,30]')
        Measure(videos[args.bv], args.start, args.duration, args.name)


if __name__ == '__main__':
    Main()
