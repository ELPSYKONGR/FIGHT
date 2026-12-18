import csv, json, math, subprocess, sys, wave
from pathlib import Path
root=Path(r"D:\codex\newfresh")
out=root/'reference/analysis/mov-output/01_阿尔法vs伞_BV1JZ4y1G742'
source=root/'reference/mov/B站火柴人HyunsDojo/【火柴人】阿尔法vs伞_BV1JZ4y1G742.mp4'
lock=json.loads((root/'config/toolchain-lock.json').read_text(encoding='utf-8-sig'))
ffmpeg=root/'.runtime/tools/ffmpeg'/lock['ffmpeg']['entry']
ffprobe=ffmpeg.with_name('ffprobe.exe')
def run(args):
    p=subprocess.run([str(x) for x in args],capture_output=True)
    if p.returncode: raise RuntimeError(p.stderr.decode('utf-8','replace')[-4000:])
    return p
probe=json.loads(run([ffprobe,'-v','error','-show_streams','-show_format','-of','json',source]).stdout)
(out/'metadata.json').write_text(json.dumps({'schema':'flashman-video-analysis-1.0','source_relative':source.relative_to(root).as_posix(),'video_name':source.name,'probe':probe},ensure_ascii=False,indent=2),encoding='utf-8')
run([ffmpeg,'-v','error','-i',source,'-vf',"fps=2,scale=320:180:force_original_aspect_ratio=decrease,pad=320:180:(ow-iw)/2:(oh-ih)/2,drawtext=font=Arial:fontsize=12:fontcolor=white:x=4:y=4:text='t=%{pts\\:hms}',tile=4x2:padding=2:margin=2:color=0x202020",'-frames:v','1','-y',out/'overview.png'])
raw=run([ffmpeg,'-v','error','-i',source,'-an','-vf','fps=24,scale=160:90,format=gray','-f','rawvideo','pipe:1']).stdout
size=160*90
frames=[raw[i:i+size] for i in range(0,len(raw)-size+1,size)]
rows=[]
for i,frame in enumerate(frames):
    vals=list(frame)
    row={'frame':i,'time_s':round(i/24,6),'mean_luma':round(sum(vals)/(len(vals)*255),6),'white_fraction':round(sum(v>=235 for v in vals)/len(vals),6),'black_fraction':round(sum(v<=20 for v in vals)/len(vals),6)}
    if i: row['frame_difference']=round(sum(abs(a-b) for a,b in zip(frame,frames[i-1]))/(len(frame)*255),6)
    rows.append(row)
with (out/'frame_metrics.csv').open('w',newline='',encoding='utf-8-sig') as f:
    w=csv.DictWriter(f,fieldnames=['frame','time_s','mean_luma','white_fraction','black_fraction','frame_difference']); w.writeheader(); w.writerows(rows)
run([ffmpeg,'-v','error','-i',source,'-vf','fps=24,scale=480:270:force_original_aspect_ratio=decrease,pad=480:270:(ow-iw)/2:(oh-ih)/2','-q:v','3','-y',out/'frames/f%04d.jpg'])
(out/'analysis_summary.md').write_text(f'''# 视频分析结果

- 视频：`{source.name}`
- 相对路径：`{source.relative_to(root).as_posix()}`
- 分析批次：视频分析 1.0 首片
- 方法：ffprobe 媒体事实、FFmpeg 24 FPS 全帧解码、160×90 灰度运动指标、2 FPS 概览图和逐帧 JPEG。
- 首轮人工复核重点：多人身份、镜头变化、武器/特效层、接触事件、支撑和动作结果。
- 自动指标是筛选证据，不能直接替代人工动作语义标注。

## 输出

- `metadata.json` 媒体流与时间戳事实
- `overview.png` 低密度时间概览
- `frame_metrics.csv` 全片逐帧亮度、黑白比例和帧差
- `frames/` 全片逐帧复核图
''', encoding='utf-8')
print(json.dumps({'video':source.name,'frames':len(frames),'output':str(out.relative_to(root))},ensure_ascii=False))
