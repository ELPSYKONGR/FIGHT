import {marks} from './marks.mjs'
import {G,K} from './detail.mjs'
import {blade,umbrella,cord} from './objects.mjs'
import {m,raw,read,round,dump,seq,t,metrics,span,dir,out,hash,motion} from './base.mjs'
import fs from 'node:fs'
import {createCanvas} from '@napi-rs/canvas'
const camera=read('camera.json').frames, rgb=raw(),actors={G,K}
const names=['Head','Hip','Chest','ElbowA','WristA','ElbowB','WristB','KneeA','FootA','KneeB','FootB']
const point=(arr,i)=>arr?.[i]==null?null:[arr[i]*8,arr[i+1]*8]
const more=[]
for(let f=3;f<=225;f++){
if(marks.some(r=>r[0]===f))continue
more.push(f)
}
console.log('unmarked',more)
const frames=[],tracks=[],weapons=[]
const cut=(s,e,f)=>f>=s&&f<=e
const U='unknown'
const hide=(id,f)=>f<=2||f>=226?'暗场':f<11?'淡入':id==='K'&&cut(143,158,f)?'画外或伞后':cut(160,162,f)?'伞面或强光':cut(212,225,f)?'暗角':cut(67,81,f)?'近身重叠':id==='G'&&cut(173,190,f)?'右缘裁切风险':id==='K'&&cut(172,181,f)?'下缘裁切风险':[37,45,53,60,113,120,125,130,143,194].includes(f)?'特效重叠':'未见整身遮挡'
const obj=(row,f,id)=>{
 const r=row.find(x=>x[0]===f), grip=point(r,1), end=point(r,3),base=point(r,5)??grip
 return {grip,end,base,angle_deg:end&&base?round(Math.atan2(end[1]-base[1],end[0]-base[0])*180/Math.PI):null,
 state:f<3||f>225?U:id==='W2'&&cut(191,203,f)?'线端锥形物，身份待核':id==='W2'&&(cut(142,162,f))?'开伞或伞面遮挡':r?'轴向采样':'无可靠轴向采样',confidence:grip?'中':end?'低':U}
}
const contours=createCanvas(480,240),ctx=contours.getContext('2d'),buf=ctx.createImageData(480,240)
const atlas=createCanvas(480*6,240*3),ac=atlas.getContext('2d')
const sample=[24,35,45,60,75,83,86,113,120,142,152,159,163,175,179,184,194,225]
const edges=fs.openSync(dir+'masks.rgb','w')
for(let f=0;f<252;f++){
const cam=camera[f],row=marks.find(a=>a[0]===f),pic=rgb[f],p={f,s:t[f]},tr={f,s:t[f]}
const w={f,s:t[f],W1:obj(blade,f,'W1'),W2:obj(umbrella,f,'W2')}
const line=cord.find(x=>x[0]===f)
w.L1a=line?[1,3,5,7].map(i=>point(line,i)):null
weapons.push(w)
const mask=new Uint8Array(480*240)
for(const id of ['G','K']){
const j=id==='G'?1:5,head=point(row,j),hip=point(row,j+2),d=actors[id][f]
const values=[head,hip,...seq(0,8).map(a=>point(d,a*2))]
const all=Object.fromEntries(names.map((key,i)=>[key,values[i]]))
p[id]={screen:all,local:Object.fromEntries(names.map((key,i)=>[key,hip&&values[i]?values[i].map((v,k)=>v-hip[k]):null])),level:'L2',confidence:!hip?U:[45,97,99,120].includes(f)||f<=10||f>=212||cut(160,162,f)?'低':'中',limit:hide(id,f)}
const rel=hip&&cam.xy?hip.map((q,i)=>round((q-cam.xy[i])/cam.scale)):null
tr[id]={screen_hip:hip,relative_hip:rel,head,source:row?'网格估读':'未采样',limit:p[id].limit}
}
let bottom=239,left=0,right=479
const bright=(k)=>pic[k*3]>19||pic[k*3+1]>24||pic[k*3+2]>24
if(f>=10&&f<226){
while(bottom>120&&seq(0,479).filter(x=>bright(bottom*480+x)).length<120)bottom--
while(left<220&&seq(25,190).filter(y=>bright(y*480+left)).length<45)left++
while(right>220&&seq(25,190).filter(y=>bright(y*480+right)).length<45)right--
}
const q=p.K.screen,center=q.Hip||q.Head
let gcount=0,kcount=0
const spans={}
for(let y=0;y<240;y++)for(let x=0;x<480;x++){
 const i=y*480+x,k=i*3,r=pic[k],g=pic[k+1],b=pic[k+2]
 if(f<3||f>225)continue
 if(g-r>19&&g-b>45&&g>=70){mask[i]=1;gcount++}
 else if(center&&f>=10&&x>left+1&&x<right-1&&y<bottom&&r<13&&g<13&&b<14&&((x-center[0]/4)**2+(y-center[1]/4)**2<=(77*(cam.scale||1))**2)){
 mask[i]=2;kcount++
 }
}
for(let i=0;i<mask.length;i++){
 const k=i*4,lab=mask[i],edge=lab&&[i-1,i+1,i-480,i+480].some(a=>mask[a]!==lab)
 buf.data[k]=edge?lab===1?188:72:lab?34:14;buf.data[k+1]=edge?lab===1?230:192:lab?68:21;buf.data[k+2]=edge?lab===1?66:255:lab?79:28;buf.data[k+3]=255
}
fs.writeSync(edges,mask)
tr.G.mask_n=gcount;tr.K.mask_n=kcount;tr.crop=f>=10&&f<226?[left,right,bottom]:null
if(sample.includes(f)){
const j=sample.indexOf(f),x=(j%6)*480,y=Math.floor(j/6)*240
ctx.putImageData(buf,0,0);ac.drawImage(contours,x,y);ac.fillStyle='white';ac.font='20px Consolas';ac.fillText('F'+f,x+20,y+29)
}
tracks.push(tr);frames.push(p)
}
fs.closeSync(edges)
fs.writeFileSync(out+'contours.png',atlas.toBuffer('image/png'))
dump('poses.json',{space:'原片 1920×960，左上原点，右下为正。local 是相对同帧髋的屏幕差。null=unknown。',method:'Codex 按原画 240×120 网格估读，8 px 量化，肢段重叠处只记录可辨或有前后连续性依据的候选。A/B 在片段内依轨迹编号，不能当成解剖左右。未给出深度。',joints:names,frames})
dump('tracks.json',{space:'屏幕 px，relative_hip=(screen_hip−背景标志)/相对尺度，单位 F24 参考像素。不是三维世界位移。null=unknown。',method:'网格估读头和髋。mask_n 按 480×240 取色候选计数。G 绿通道≥70 且比红、蓝分别高 19、45 以上。K 为髋附近半径 77×scale 内且 RGB<13/13/14 的暗区，剔除边框。黑伞、残影与暗角、绿色拖影可能混入，禁止按面积直接估重心。crop 为分析图亮区左右下界。',frames:tracks})
dump('objects.json',{method:'原片屏幕 px，细杆、刃和伞尖按网格估读。grip 是手柄或腕部邻近候选，end 为轴上最远可读点或伞面中心，base 为起算点，遮挡时可缺。角度向右 0°，顺时针为正。线端四点仅示意曲线，非长度测量。null=unknown，弧面与杆身分层。',frames:weapons})
console.log(Object.fromEntries(['G','K'].map(id=>[id,[frames.filter(p=>p[id].screen.Head).length,frames.filter(p=>p[id].screen.Hip).length,frames.filter(p=>p[id].screen.Chest).length,tracks.filter(p=>p[id].relative_hip).length]])))
console.log(['W1','W2'].map(id=>weapons.filter(r=>r[id].end).length))
