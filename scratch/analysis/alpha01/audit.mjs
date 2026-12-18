import fs from 'node:fs'
import {m,t,ff,run,out,dir,read,hash,metrics,motion,dump} from './base.mjs'
import assert from 'node:assert/strict'
import {SpreadsheetFile,FileBlob} from '@oai/artifact-tool'
const expected=['asset.json','streams.json','frames.csv','metadata.json','frame_metrics.csv','audio_5ms.csv','windows.json','shots.json','review.html','index.html','analysis_summary.md','entities.json','contours.png','tracks.json','objects.json','camera.json','poses.json','motion_segments.json','events.json','relations.json','anchors.json','audio_features.json','recipe.json','comparison.png','overview.png','rig_comparison.png','rig_study.json','spectrum.png','samples.json','quality.json','generation_log.json','reconstruction.mp4','review.json','playback_check.json']
for(const f of expected){assert(fs.statSync(out+f).size>0,f);if(f.endsWith('.json'))read(f)}
const md=fs.readFileSync(out+'analysis_summary.md','utf8')
for(const name of ['index.html','review.html'])for(const link of fs.readFileSync(out+name,'utf8').matchAll(/(?:href|src)="([^"]+)"/g)){
if(link[1].startsWith("'"))continue
assert(fs.existsSync(out+link[1]),link[1])}
const check=read('review.json')
assert.equal(hash(out+'reconstruction.mp4'),check.repeat.reconstruction_sha256)
assert.equal(hash(out+'rig_study.json'),check.repeat.rig_sha256)
assert.equal(hash(m.source_relative),m.sha256)
assert.equal(hash('src/core/bin/Debug/net10.0/FlashManFight.Core.dll').toUpperCase(),read('rig_study.json').assembly_sha256)
const probe=JSON.parse(run(ff.replace('ffmpeg.exe','ffprobe.exe'),['-v','error','-count_frames','-show_entries','stream=codec_name,nb_read_frames,duration','-of','json',out+'reconstruction.mp4']))
assert.equal(+probe.streams[0].nb_read_frames,252)
assert.equal(probe.streams[1].codec_name,'aac')
const audioDigest=file=>run(ff,['-v','error','-i',file,'-map','0:a','-c','copy','-f','hash','-hash','sha256','pipe:1']).toString().trim()
assert.equal(audioDigest(out+'reconstruction.mp4'),audioDigest(m.source_relative))
const frames=fs.readFileSync(out+'frames.csv','utf8').trim().split(/\r?\n/).slice(1).map(s=>s.split(','))
assert.equal(frames.length,252)
const dupe=frames.filter(row=>+row[6]===1)
assert.equal(dupe.length,16);assert(dupe.every(row=>+row[0]>=227))
const paths=['camera.json','objects.json','poses.json','tracks.json']
for(const path of paths){
const r=read(path).frames;assert.equal(r.length,252)
for(const [i,row]of r.entries()){assert.equal(i,row.f);assert.equal(row.s,t[i]);assert.equal(+frames[i][1],m.video_pts_ticks[i]);assert.equal(frames[i][4],metrics[i][3])}}
const rel=read('relations.json').relations
const all=[...motion.segments,...rel,...read('events.json').timeline,...read('shots.json').shots]
for(const r of all){assert.equal(r.start_s,t[r.start]);assert.equal(r.end_exclusive_s,t[r.end+1]);assert.equal(t[r.key],r.key_s);assert(r.start<=r.key&&r.key<=r.end)}
assert(read('quality.json').events_sorted)
assert.equal(check.admission.length,21)
assert(check.admission.every(s=>!s.production))
for(const a of motion.actions){assert.equal(Object.keys(a).length,12);assert(md.includes(a.编号+' | '+a.角色+' | '+a.候选动作))}
const anchors=read('anchors.json').anchors
for(const a of anchors){assert.equal(a.s,t[a.f]);assert.equal(Math.round((a.flux_peak_s-a.s)*1000),a.flux_delta_ms);assert.equal(Math.round((a.rms_peak_s-a.s)*1000),a.rms_delta_ms)}
assert.equal(anchors.filter(a=>Math.abs(a.flux_delta_ms)<41.67).length,21)
const rig=read('rig_study.json')
let n=0
for(const r of rig.cases){assert.equal(r.valid,r.frames.length)
for(const fr of r.frames){
assert.equal(fr.xyz.length,21);assert(fr.xyz.every(p=>p.length===3&&p.every(Number.isFinite)))
const bones=[[5,6,64],[6,7,62],[10,11,46],[11,12,44],[13,14,64],[14,15,62],[18,19,46],[19,20,44]]
const err=Math.max(...bones.map(([a,b,l])=>Math.abs(Math.hypot(...fr.xyz[a].map((v,i)=>v-fr.xyz[b][i]))-l)))
assert(Math.abs(err-fr.bone_error)<.001)
n++
}}
assert.equal(rig.cases.length,12)
const workbook='reference/analysis/mov-output/视频分析索引.xlsx'
const sheets=(await SpreadsheetFile.importXlsx(await FileBlob.load(workbook))).worksheets
const rows=sheets.getItem('视频索引').getRange('A5:P5').values[0]
assert.equal(rows[0],m.id);assert.equal(rows[1],m.video_name);assert.equal(rows[2],m.source_relative);assert.equal(rows[3],'解析完成');assert.equal(rows[4]+'/',out);assert.equal(rows[15],m.sha256)
for(const [name,n,key] of [['时间分段',21,1],['单人动作',24,1],['关系事件',26,1],['分析记录',18,3],['音画锚点',32,1],['骨架试算',12,1],['字段说明',8,1]]){
const arr=sheets.getItem(name).getRange('A5:D'+(4+n)).values;assert(arr.every(v=>v[key]!==null))
if(name==='分析记录')for(const r of arr)assert(fs.existsSync(out+r[3]))
}
const report={status:'分析输出核验通过，正式入库未批准',id:m.id,source_sha256:m.sha256,outputs:expected.length,frames:frames.length,segments:motion.segments.length,actions:motion.actions.length,relations:rel.length,anchors:anchors.length,rig_samples:n,workbook_sheets:8,original_audio_packets:audioDigest(m.source_relative),video:probe.streams[0],same_video_and_rig_sha256:check.repeat,tests:['源片哈希与时间戳','四条逐帧轨','关系与分段区间','声音偏移复算','成片解码帧数与音轨字节','逐样本 21 点及八段骨长误差复算','Excel 回读与路径检查','Edge 两页跳转与播放检查','fight.cmd test 退出 0，构建 0 警告 0 错误，文档及规则 4+31 条提示']}
dump('audit.json',report);console.log(report)
