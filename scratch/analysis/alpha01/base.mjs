import fs from 'node:fs'
import {execFileSync} from 'node:child_process'
import {createHash} from 'node:crypto'
export const dir='scratch/analysis/alpha01/',out='reference/analysis/mov-output/01_阿尔法vs伞_BV1JZ4y1G742/'
export const read=name=>JSON.parse(fs.readFileSync(out+name))
export const dump=(name,obj)=>fs.writeFileSync(out+name,typeof obj==='string'?obj:JSON.stringify(obj,null,1)+'\n')
export const hash=file=>createHash('sha256').update(fs.readFileSync(file)).digest('hex')
export const m=read('metadata.json'), motion=read('motion_segments.json'), t=m.video_pts_ticks.map(v=>v/16000).concat(10.499)
export const ff='.runtime/tools/ffmpeg/'+JSON.parse(fs.readFileSync('config/toolchain-lock.json','utf8').replace(/^\uFEFF/,'')).ffmpeg.entry
export const run=(exe,args,opts={})=>execFileSync(exe,args,{maxBuffer:160e6,windowsHide:true,...opts})
export const round=(x,d=2)=>+x.toFixed(d),seq=(a,b)=>Array.from({length:b-a+1},(_,i)=>a+i)
export const raw=()=>{if(!fs.existsSync(dir+'v.rgb'))run(ff,['-v','error','-i',m.source_relative,'-vf','scale=480:240','-fps_mode','passthrough','-pix_fmt','rgb24','-f','rawvideo','-an','-y',dir+'v.rgb'])
const all=fs.readFileSync(dir+'v.rgb');return seq(0,251).map(f=>all.subarray(f*345600,(f+1)*345600))}
export const span=(a,b,k=a)=>({start:a,end:b,start_s:t[a],end_exclusive_s:t[b+1],key:k,key_s:t[k]})
export const metrics=fs.readFileSync(out+'frame_metrics.csv','utf8').trim().split(/\r?\n/).slice(1).map(x=>x.split(','))
