import fs from 'node:fs';
import {execFileSync} from 'node:child_process';
import {createHash} from 'node:crypto';
import path from 'node:path';
const out='reference/analysis/mov-output/01_阿尔法vs伞_BV1JZ4y1G742';
const data=JSON.parse(fs.readFileSync(out+'/metadata.json'));
const src=data.source_relative;
const ffmpeg='.runtime/tools/ffmpeg/'+JSON.parse(fs.readFileSync('config/toolchain-lock.json','utf8').replace(/^\uFEFF/,'')).ffmpeg.entry;
const probe=ffmpeg.replace('ffmpeg.exe','ffprobe.exe');
const run=(exe,args)=>execFileSync(exe,args,{windowsHide:true,maxBuffer:128*1024*1024});
const frames=JSON.parse(run(probe,['-v','error','-select_streams','v:0','-show_frames','-show_entries','frame=best_effort_timestamp,best_effort_timestamp_time,duration_time','-of','json',src])).frames;
const times=frames.map(f=>+f.best_effort_timestamp_time);
const video=data.probe.streams[0];
const audio=data.probe.streams[1];
const ff=(...args)=>run(ffmpeg,['-nostdin','-v','error','-xerror','-i',src,...args]);
const wave=ff('-vn','-ac','1','-ar','16000','-f','s16le','pipe:1');
const rms=[];
for(let i=0;i+160<=wave.length;i+=160){
  let power=0;
  for(let j=i;j<i+160;j+=2) power+=(wave.readInt16LE(j)/32768)**2;
  rms.push(Math.sqrt(power/80));
}
const peaks=[];
for(let i=16;i<rms.length-4;i++){
  const base=rms.slice(i-16,i).reduce((a,b)=>a+b,0)/16;
  if(rms[i]>=.035 && rms[i]>base*1.6 && rms[i]===Math.max(...rms.slice(i-4,i+5))) peaks.push(i);
}
const selected=[];
for(const i of peaks.sort((a,b)=>rms[b]-rms[a])) if(selected.every(j=>Math.abs(i-j)>=16)) selected.push(i);
selected.sort((a,b)=>a-b);
const csv=(name,lines)=>fs.writeFileSync(out+'/'+name,'\uFEFF'+lines.map(line=>line.join(',')).join('\r\n')+'\r\n');
csv('audio_5ms.csv',[['time_s','rms','peak_candidate'],...rms.map((v,i)=>[i/200,v.toFixed(6),+selected.includes(i)])]);
const raw=ff('-an','-vf','scale=320:160','-pix_fmt','rgb24','-fps_mode','passthrough','-f','rawvideo','pipe:1');
const size=320*160*3;
if (raw.length!==size*252 || times.length!==252 || times.some((v,i)=>i&&v<=times[i-1])) throw Error('frame count or PTS');
ff('-an','-vf','scale=480:240,pad=480:270:0:14','-fps_mode','passthrough','-q:v','2','-start_number','1','-y',out+'/frames/f%04d.jpg');
const rows=[];
let prev;
for(let f=0;f<252;f++){
  const img=raw.subarray(f*size,(f+1)*size);
  let sum=0, light=0,dark=0,diff=0,n=0,x=0,y=0;
  const gray=new Uint8Array(size/3);
  for(let k=0;k<gray.length;k++){
    const r=img[k*3],g=img[k*3+1],b=img[k*3+2];
    const l=Math.round(.2126*r+.7152*g+.0722*b);
    gray[k]=l;
    sum+=l;
    light+=+(l>=235);
    dark+=+(l<=20);
    if(prev)diff+=Math.abs(l-prev[k]);
    if(g>=100 && g-r>=20 && g-b>=60){ n++; x+=k%320+.5; y+=Math.floor(k/320)+.5; }
  }
  const ratio=v=>(v/gray.length).toFixed(6);
  const frameFile='frames/f'+String(f+1).padStart(4,'0')+'.jpg';
  const end=times[f+1]??Number(video.duration);
  const a=rms.slice(Math.ceil(times[f]*200),Math.ceil(end*200));
  rows.push([f,times[f],end,frameFile,ratio(sum/255),ratio(light),ratio(dark),f?ratio(diff/255):'',n,n>=30?(x/n*6).toFixed(1):'',n>=30?(y/n*6).toFixed(1):'',Math.max(...a).toFixed(6)]);
  prev=gray;
}
csv('frame_metrics.csv',[['frame','time_s','end_exclusive_s','image','mean_luma','white_fraction','black_fraction','frame_difference','green_pixels_320x160','green_center_x_px','green_center_y_px','max_rms_5ms'],...rows]);
data.probe.format.filename=src;
data.id='VID-0001';
data.bv='BV1JZ4y1G742';
data.sha256=createHash('sha256').update(fs.readFileSync(src)).digest('hex');
data.analysis_date='2026-12-17';
data.method={ffmpeg:run(ffmpeg,['-version']).toString().split('\n')[0].trim(),time:'视频流显示时间戳，末段截至视频轨时长。F0 对应 f0001.jpg。',frames:'480×240 居中补边至 480×270，上边 14 px。按显示顺序逐帧解码。',metrics:'320×160 RGB，亮度权重 0.2126/0.7152/0.0722，白 ≥235，黑 ≤20。帧差为相邻灰度平均绝对差除以 255。',green:'G≥100 且 G−R≥20、G−B≥60。至少 30 像素取中心均值，换算至 1920×960 原画坐标。',audio:'单声道 16 kHz PCM，5 ms 分窗，RMS≥0.035，超过前 80 ms 均值 1.6 倍，±20 ms 局部极大，按强度保留间隔至少 80 ms 的峰。末尾不足 5 ms 略去。'};
data.video_pts_ticks=frames.map(x=>x.best_effort_timestamp);
data.peak_times_s=selected.map(i=>i/200);
fs.writeFileSync(out+'/metadata.json',JSON.stringify(data,null,2));
console.log(data.sha256, data.peak_times_s, 'max',Math.max(...rms),'peak tail',Math.max(...rms.slice(1884)));
console.log(rows.filter(row=>[37,45,53,60,81,86,87,88,113,120,125,130,143,158,159,160,161,162,163,172,179,194,225,226,251].includes(row[0])).map(row=>[row[0],row[1],...row.slice(8)].join(' ')).join('\n'));
console.log('missing',rows.filter(r=>!r[9]).map(r=>r[0]));
console.log('top',rows.slice().sort((a,b)=>b[7]-a[7]).slice(0,8).map(r=>[r[0],r[7]]));
