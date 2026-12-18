import {raw,round,dir,dump,seq,t} from './base.mjs'
import fs from 'node:fs'
const frames=raw(),ref=frames[24]
const patterns=[]
for(let y=57;y<174;y+=3)for(let x=167;x<284;x+=3){
const i=(y*480+x)*3,red=ref[i],blue=ref[i+2]
if(blue-red>=10&&red>60&&red<105)patterns.push([x-226,y-116])
}
const bg=[]
for(let f=0;f<252;f++){
const rgb=frames[f],rec={f,s:t[f],xy:null,scale:null,confidence:'unknown'}
bg.push(rec)
if(f<5||f>=226)continue
const mask=new Uint8Array(480*240)
let sx=0,sy=0,n=0
for(let i=0;i<mask.length;i++){
 const k=i*3,r=rgb[k],g=rgb[k+1],b=rgb[k+2]
 if(b-r>= (f<11?4:8)&&b-r<=26&&Math.abs(g-r)<6&&r>=(f<13?11:29)&&r<=122){
 mask[i]=1;sx+=i%480;sy+=Math.floor(i/480);n++
 }}
if(n<100)continue
let best=0,X=0,Y=0,S=0
function scan(x0,y0,r,dy,dx,min,max,ds,stride){
for(let scale=min;scale<=max+.0001;scale+=ds)
for(let y=Math.max(46,y0-r);y<=Math.min(174,y0+r);y+=dy)
for(let x=Math.max(0,x0-r);x<=Math.min(410,x0+r);x+=dx){
let score=0
for(let j=0;j<patterns.length;j+=stride){
const [a,b]=patterns[j],u=Math.round(a*scale+x),v=Math.round(b*scale+y)
if(u>=0&&u<480&&v>=0&&v<240)score+=mask[v*480+u]
}
score=score*stride/patterns.length
if(score>best){X=x;Y=y;S=scale;best=score}
}}
scan(Math.round(sx/n),Math.round(sy/n),84,5,5,.8,1.52,.09,5)
let p=[X,Y,S];best=0
scan(p[0],p[1],6,1,1,p[2]-.09,p[2]+.09,.02,1)
rec.score=round(best,3)
if(best>=.50&&S>=.80){rec.xy=[X*4,Y*4];rec.scale=round(S);rec.confidence=best>=.63?'中':'低'}
}
const norm=bg[24].scale
for(const r of bg)if(r.scale)r.scale=round(r.scale/norm,3)
dump('camera.json',{origin:'F24 中央放射纹 (904,464)，原图 px，向右向下。xy 为该标志估计位置，scale 为相对 F24 尺度。不可当作三维相机。',method:'480×240 参考图中蓝灰纹理点集做多尺度平移匹配。得分为匹配点占比，低于 0.50 或原始尺度低于 0.80 留空。遮挡、非均匀缩放、暗角处不确定。',frames:bg})
console.log('points',patterns.length,'null',bg.filter(x=>x.f<226&&!x.xy).map(x=>x.f))
for(let i=0;i<226;i+=10)console.log(i,bg.slice(i,i+10).map(x=>x.xy?[x.xy[0]/4,x.xy[1]/4,x.scale,x.score].join('/'):'.').join(' '))
fs.writeFileSync(dir+'cam.txt',bg.map(x=>x.f+' '+[x.xy?.[0]/4,x.xy?.[1]/4,x.scale,x.score].join(' ')).join('\n'))
