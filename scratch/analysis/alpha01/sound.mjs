import {ff,run,t,m,metrics,round,dump,out,dir,span,seq,read} from './base.mjs'
import fs from 'node:fs'
import {createCanvas} from '@napi-rs/canvas'
const mono=run(ff,['-v','error','-i',m.source_relative,'-vn','-ac','1','-ar','16000','-t',m.probe.format.duration,'-f','s16le','pipe:1'])
const N=512,a=new Float64Array(N),b=new Float64Array(N),hz=16000/N
const win=seq(0,N-1).map(i=>.5-.5*Math.cos(2*Math.PI*i/(N-1)))
const frames=[],spectra=[]
for(let i=0;i+80<=mono.length/2;i+=80){
for(let j=0;j<N;j++){let at=i+j-256;a[j]=at<0||at>=mono.length/2?0:mono.readInt16LE(at*2)/32768*win[j];b[j]=0}
for(let j=1,k=0;j<N;j++){let bit=N>>1;while(k&bit){k^=bit;bit>>=1}k^=bit
if(j<k)[a[j],a[k]]=[a[k],a[j]]}
for(let n=2;n<=N;n*=2)for(let j=0;j<n/2;j++){
const c=Math.cos(2*Math.PI*j/n),s=-Math.sin(2*Math.PI*j/n)
for(let u=j;u<N;u+=n){const v=u+n/2,x=c*a[v]-s*b[v],y=s*a[v]+c*b[v]
a[v]=a[u]-x;b[v]=b[u]-y;a[u]+=x;b[u]+=y}}
const spectrum=[],power=[0,0,0];let flux=0,weight=0,mag=0
for(let j=1;j<=256;j++){
const v=Math.hypot(a[j],b[j])/128,db=Math.log1p(120*v)
flux+=Math.max(0,db-(spectra.at(-1)?.[j-1]??db))
spectrum.push(db);power[j<8?0:j<64?1:2]+=v*v;weight+=v*hz*j;mag+=v
}
spectra.push(spectrum)
frames.push({s:i/16000,flux:round(flux,4),band_power:power.map(x=>round(x,6)),centroid_hz:mag?round(weight/mag):null})
}
const x=frames.map(v=>v.flux),mean=x.reduce((a,b)=>a+b)/x.length
const ac=seq(60,200).map(k=>{let a=0,b=0,c=0;for(let i=k;i<x.length;i++){const u=x[i]-mean,v=x[i-k]-mean;a+=u*v;b+=u*u;c+=v*v}return {period_s:k/200,bpm:round(12000/k),correlation:round(a/Math.sqrt(b*c),4)}})
const beats=[]
for(const v of ac.sort((a,b)=>b.correlation-a.correlation))if(beats.length<3&&beats.every(b=>Math.abs(b.period_s-v.period_s)>.045))beats.push(v)
const peaks=[],q=[...x].sort((a,b)=>a-b)[Math.floor(x.length*.9)]
for(const p of frames.filter(v=>v.flux>=q).sort((a,b)=>b.flux-a.flux))if(peaks.every(v=>Math.abs(p.s-v.s)>=.07))peaks.push(p)
peaks.sort((a,b)=>a.s-b.s)
const hit=[17,28,37,45,53,60,67,81,86,93,107,113,120,125,130,138,143,146,148,152,156,159,162,172,179,184,191,194,206,212,225,226]
const near=(list,s)=>list.reduce((a,b)=>Math.abs(a-s)<Math.abs(b-s)?a:b)
const anchors=hit.map(f=>{const s=t[f],p=near(peaks.map(p=>p.s),s),r=near(m.peak_times_s,s),delta=Math.round((p-s)*1000)
return {f,s,flux_peak_s:p,flux_delta_ms:delta,rms_peak_s:r,rms_delta_ms:Math.round((r-s)*1000),match:Math.abs(delta)<=1000/24?'±1 帧内，候选':'不配对'}})
dump('audio_features.json',{source:m.source_relative,version:'1.0b',method:'16 kHz 单声道，512 点居中 Hann 窗，5 ms 步长。频带为 (0,250)、[250,2000)、[2000,8000] Hz。flux 为正向 log(1+120×幅度) 差和。前 10% 强度按 70 ms 去重。自相关搜索 0.30–1.00 s，按 45 ms 分离候选。',rms_peaks_s:m.peak_times_s,beat_candidates:beats,strong_transients:peaks.slice().sort((a,b)=>b.flux-a.flux).slice(0,8),phrase_candidates:[[0,1.542,'掠过、脚步样短促声'],[1.542,3.375,'清脆冲击与连续摩擦'],[3.375,4.458,'沉响与快速掠过'],[4.458,6.625,'爆响和高频交替'],[6.625,8.083,'重音、滑动、再次聚集'],[8.083,9.417,'金属亮响与低频衰减'],[9.417,10.541202,'尾响及末尾掠过声']],music:'听辨以音效为主。以上是音效分组假设，自动周期不稳定，不认定 BPM、乐曲强拍或乐句。',peaks,frames})
dump('anchors.json',{version:'1.0b',source:'audio_features.json / audio_5ms.csv',confidence:'低，最近邻只用于定位，存在一峰多用。正号代表声音较晚。',method:'每个画面事件按显示时间分别取最近频谱变化和 RMS 候选。超过 ±1 原片帧不标同步。',manual:[],revisions:['保留初析 RMS 候选。增加高频谱变化候选，并列核对。'],anchors})
console.log(q,beats,peaks.length,anchors.map(a=>[a.f,a.flux_delta_ms,a.rms_delta_ms].join(':')).join(' '))
const cv=createCanvas(1600,520),ctx=cv.getContext('2d')
ctx.fillStyle='#101923';ctx.fillRect(0,0,1600,520)
const ox=64,ww=1500,tx=s=>ox+s/10.541202*ww
for(let i=0;i<spectra.length;i++)for(let j=0;j<256;j++){
const v=Math.min(1,spectra[i][j]/3.3)
ctx.fillStyle='rgb('+[Math.floor(v*v*255+6),Math.floor(v*207+23),Math.floor(52+153*Math.sin(v*2.9))].join(',')+')'
ctx.fillRect(Math.floor(tx(i/200)),331-j,1,1)}
ctx.font='16px Consolas';ctx.fillStyle='#c2dfec';ctx.fillText('01   /   SPECTRUM  (Hz)                                  02   /   TRANSIENTS  +  VISUAL MARKS',64,29)
for(const k of [0,2,4,6,8])ctx.fillText(k+'k',17,335-k*32)
for(const p of frames){ctx.fillStyle='#5cd9dd';ctx.fillRect(tx(p.s),464,1,-p.flux/Math.max(...x)*114)}
for(const p of peaks){ctx.fillStyle='#ffb35c';ctx.fillRect(tx(p.s),464,2,-p.flux/Math.max(...x)*114)}
for(const f of [37,45,53,60,81,86,113,120,125,130,143,152,162,172,179,194,212,226]){
ctx.fillStyle='#d3ed84';ctx.fillText('F'+f,tx(t[f])-14,[120,130,152].includes(f)?45:62);ctx.fillStyle='#d3ed8488';ctx.fillRect(tx(t[f]),69,1,404)}
for(const sec of seq(0,10)){ctx.fillStyle='#c2dfec';ctx.fillText(sec+'s',tx(sec)-4,496)}
fs.writeFileSync(out+'spectrum.png',cv.toBuffer('image/png'))
