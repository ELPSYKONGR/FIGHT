import {execFileSync} from "node:child_process"
const raw=execFileSync('./.runtime/tools/ffmpeg/ffmpeg-8.1.1-essentials_build/bin/ffmpeg.exe',['-v','error','-i','reference/mov/B站火柴人HyunsDojo/【火柴人】阿尔法vs伞_BV1JZ4y1G742.mp4','-vf',"select='between(n,86,88)+between(n,173,184)',scale=320:160",'-pix_fmt','gray','-fps_mode','passthrough','-f','rawvideo','pipe:1'],{windowsHide:true,maxBuffer:2000000})
for(const [base,n,x,y] of [[0,3,44,27],[3,12,90,22]])for(let i=base;i<base+n;i++){
let err=Infinity,best
for(let dx=-40;dx<=40;dx++) for(let dy=-18;dy<=18;dy++){
let s=0
for(let a=y;a<y+29;a++)for(let b=x;b<x+46;b++){const p=a*320+b;s+=Math.abs(raw[base*51200+p]-raw[i*51200+p+dy*320+dx])}
if(s<err){err=s;best=[dx*6,dy*6,(s/1334).toFixed(2)]}
}
console.log(base===0?86+i:170+i,best)
}
