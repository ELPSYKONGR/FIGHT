import {read,raw,out,dir,m,t,round,seq,span,metrics,hash,run,ff,dump} from './base.mjs'
import {createCanvas} from '@napi-rs/canvas'
import fs from 'node:fs'
const poses=read('poses.json'),cam=read('camera.json').frames,objs=read('objects.json').frames,tracks=read('tracks.json').frames,S=read('motion_segments.json').segments,ev=read('events.json').timeline
const {frames:P}=poses
const ids=['G','K'],bones=[['Head','Chest'],['Chest','Hip'],...['A','B'].flatMap(i=>[['Chest','Elbow'+i],['Elbow'+i,'Wrist'+i],['Hip','Knee'+i],['Knee'+i,'Foot'+i]])]
const recipe={video:m.id,sha256:m.sha256,version:'1.0b',source:'poses.json / camera.json / objects.json / events.json',coordinates:'空间为二维分析图，屏幕 px 向右向下。局部关节相对髋，整体轨相对放射纹。深度和解剖左右未知。',bones,windows:[{...span(86,88,87),id:'G',title:'伸腿保持'},{...span(173,184,179),id:'G',title:'下落压低'},{...span(173,184,181),id:'K',title:'翻身恢复'}],method:'全片按源 PTS 和原画网格绘制。只有头、髋的帧用虚线示轴。关节缺测则不连线，不做遮挡补全。局部动作样本先消除相机平移、尺度，再取相邻关节线性插值。60/120 Hz 各自求值，只用于屏幕参考。',mapping:'参考 src/core/Solo/SparkyTrack.cs 的头、胸、髋、肘、腕、膝、脚 11 点。导入前补全空值、核对身份和固定骨长，不直接写入核心。'}
dump('recipe.json',recipe)
const samples=[]
for(const clip of recipe.windows){
const {id,start,end}=clip
for(const rate of [60,120]){
const rows=[]
for(let j=0;j/rate<=t[end]-t[start]+1e-9;j++){
const sec=t[start]+j/rate
let i=start;while(i<end-1&&sec>t[i+1])i++
const u=(sec-t[i])/(t[i+1]-t[i])
const interp=(a,b)=>!a||!b?null:a.map((v,k)=>round(v+(b[k]-v)*u))
const loc=r=>Object.fromEntries(poses.joints.map(k=>[k,P[r][id].local[k]?.map(v=>v/cam[r].scale)??null]))
const a=loc(i),b=loc(i+1)
rows.push({j,clip_s:round(j/rate,7),source_s:round(sec,7),source_frames:[i,i+1],hip:interp(tracks[i][id].relative_hip,tracks[i+1][id].relative_hip),local:Object.fromEntries(poses.joints.map(k=>[k,interp(a[k],b[k])]))})
}
samples.push({window:clip.title,id,rate,rows})}}
dump('samples.json',{method:'起点至末关键姿态的等步长线性求值。任一端缺测的点留空。末时间不整除时不重复端点。局部坐标和髋均按 F24 参考尺度。',samples})
const hidden=read('relations.json').relations
const dist=(a,b)=>a&&b?round(Math.hypot(...a.map((v,i)=>v-b[i]))):null
const range=x=>x.length?[Math.min(...x),Math.max(...x)]:null
const stats=data=>{const arr=data.filter(v=>v!=null).sort((a,b)=>a-b);return {count:arr.length,range:range(arr),median:arr[Math.floor(arr.length/2)]??null,p90:arr[Math.floor(arr.length*.9)]??null}}
const rel=(pt,f)=>pt&&cam[f].xy?pt.map((v,i)=>(v-cam[f].xy[i])/cam[f].scale):null
const quality={}
for(const id of ids){
const w=id==='G'?'W1':'W2',grips=[]
for(const {f} of P){const a=P[f][id].screen
if(objs[f][w].grip&&a.WristA)grips.push({f,distance:dist(objs[f][w].grip,a.WristA)})}
quality[id]={heads:P.filter(p=>p[id].screen.Head).length,hips:P.filter(p=>p[id].screen.Hip).length,limb_poses:P.filter(p=>p[id].screen.Chest).length,full:P.filter(p=>Object.values(p[id].screen).every(Boolean)).length,roots:tracks.filter(p=>p[id].relative_hip).length,grip_wrist_px:stats(grips.map(x=>x.distance)),grip_flags:grips.filter(x=>x.distance>32),jumps:[]}
for(let i=4;i<=225;i++){const d=dist(tracks[i][id].relative_hip,tracks[i-1][id].relative_hip);if(d>105)quality[id].jumps.push({f:i,d})}
}
const validation=recipe.windows.map(({start,end,id,title})=>{
const rows=seq(start,end),ranges=bones.map(([a,b])=>({pair:[a,b],px:stats(rows.map(f=>dist(rel(P[f][id].screen[a],f),rel(P[f][id].screen[b],f))))}))
return {title,projected_lengths:ranges}})
const tests=[['G','FootA',86,88],['G','FootA',179,184],['K','FootB',181,184],['K','FootA',182,184]].map(([id,point,a,b])=>{
const xy=seq(a,b).map(f=>rel(P[f][id].screen[point],f).map(x=>round(x)))
return {id,point,a,b,xy,x_span:round(Math.max(...xy.map(p=>p[0]))-Math.min(...xy.map(p=>p[0]))),y_span:round(Math.max(...xy.map(p=>p[1]))-Math.min(...xy.map(p=>p[1])))}})
const contour=fs.readFileSync(dir+'masks.rgb'),images=raw()
const align={}
for(const id of ids){
const d=[]
for(let f=10;f<=225;f++)for(const [joint,pt] of Object.entries(P[f][id].screen)){
if(!pt)continue
const [x,y]=pt.map(v=>v/4)
let best=Infinity
for(let b=-12;b<=12;b++)for(let a=-12;a<=12;a++)if(x+a>=0&&x+a<480&&y+b>=0&&y+b<240&&contour[f*115200+(y+b)*480+x+a]===(id==='G'?1:2))best=Math.min(best,Math.hypot(a,b)*4)
d.push({f,joint,err:Number.isFinite(best)?round(best):null})
}
align[id]={tested:d.length,within_12px:d.filter(o=>o.err!==null&&o.err<=12).length,unmatched:d.filter(o=>o.err==null),distances_px:stats(d.map(o=>o.err)),outliers:d.filter(o=>o.err>24)}
}
const overlap=seq(86,88).map(f=>{
const foot=P[f].G.screen.FootB,head=P[f].K.screen.Head,{grip:g,end:e}=objs[f].W2
const [x,y]=[e[0]-g[0],e[1]-g[1]],k=Math.min(1,Math.max(0,((foot[0]-g[0])*x+(foot[1]-g[1])*y)/(x*x+y*y)))
return {f,foot_to_axis_px:dist(foot,[g[0]+x*k,g[1]+y*k]),foot_to_head_center_px:dist(foot,head)}
})
const axis={}
for(const w of ['W1','W2']){
const flips=[]
for(let f=1;f<252;f++){const [a,b]=[objs[f-1][w].angle_deg,objs[f][w].angle_deg];if(a!=null&&b!=null){
const diff=round(Math.abs(((b-a+540)%360)-180));if(diff>=65)flips.push([f,diff])}}
axis[w]={ends:objs.filter(v=>v[w].end).length,grips:objs.filter(v=>v[w].grip).length,large_step_deg:flips}
}
const qa={quality,validation,tests,align,overlap,axis,notes:'屏幕网格与颜色候选的最近距离只检测偏离，无独立真值。脚端变化范围包含裁切、估读和镜头误差。骨段为投影长度，不能验证深度。接近轴线只能证明投影接近。未进行刚体碰撞判定。',events_sorted:ev.every((e,i)=>!i||e.start>=ev[i-1].start)}
dump('quality.json',qa)
console.log(JSON.stringify({quality,tests,overlap,axis,align:ids.map(id=>[align[id].tested,align[id].within_12px,align[id].unmatched.length,align[id].outliers.length])}))
const canvas=createCanvas(1280,432),c=canvas.getContext('2d'),tile=createCanvas(480,240),tc=tile.getContext('2d'),buf=tc.createImageData(480,240)
const silhouette=createCanvas(480,240),scx=silhouette.getContext('2d'),maskImage=scx.createImageData(480,240)
function path(points,color,width,dash=[]){
c.beginPath();c.lineWidth=width;c.strokeStyle=color;c.setLineDash(dash)
for(const [i,p] of points.entries())i?c.lineTo(...p):c.moveTo(...p)
c.stroke();c.setLineDash([])
}
function dot(p,r,color){
c.beginPath();c.arc(...p,r,0,2*Math.PI);c.fillStyle=color;c.fill()
}
function text(s,x,y,size,color='#dfebf2'){
c.fillStyle=color;c.font=size+'px "Microsoft YaHei", Arial';c.fillText(s,x,y)
}
function draw(f){
const pix=images[f],seg=S.find(s=>s.end>=f)
for(let i=0,j=0;i<pix.length;i+=3,j+=4){buf.data[j]=pix[i];buf.data[j+1]=pix[i+1];buf.data[j+2]=pix[i+2];buf.data[j+3]=255}
tc.putImageData(buf,0,0)
c.fillStyle='#0d151d';c.fillRect(0,0,1280,432)
c.drawImage(tile,0,44,640,320)
text('原画    /    '+seg.id+'   '+seg.title,18,30,19)
text('二维重建    /    淡色为取色轮廓，虚线为头髋轴',659,30,18)
c.save();c.translate(640,44);c.beginPath();c.rect(0,0,640,320);c.clip()
c.scale(1/3,1/3);c.lineCap='round';c.lineJoin='round'
for(let j=0;j<1920;j+=160)path([[j,0],[j,960]],'#1e2b37',2)
for(let j=0;j<960;j+=160)path([[0,j],[1920,j]],'#1e2b37',2)
for(let i=0;i<115200;i++){
const label=contour[f*115200+i],o=i*4
maskImage.data[o]=label===1?170:75;maskImage.data[o+1]=label===1?225:187;maskImage.data[o+2]=label===1?87:255;maskImage.data[o+3]=label?70:0
}
scx.putImageData(maskImage,0,0);c.drawImage(silhouette,0,0,1920,960)
if(cam[f].xy){const [x,y]=cam[f].xy;path([[x-28,y],[x+28,y]],'#b2bcc8',4);path([[x,y-28],[x,y+28]],'#b2bcc8',4)}
for(const id of ids){
const sc=P[f][id].screen,col=id==='G'?'#bfea63':'#6cccec'
if(!sc.Chest&&sc.Head&&sc.Hip)path([sc.Head,sc.Hip],col,6,[10,12])
for(const [a,b] of bones)if(sc[a]&&sc[b])path([sc[a],sc[b]],col,16)
for(const [key,p] of Object.entries(sc))if(p)dot(p,key==='Head'?35*(cam[f].scale??1):key==='Hip'?15:9,key==='Hip'?'#f0f7fb':col)
}
for(const key of ['W1','W2']){
const {base,end,grip}=objs[f][key]
if(base&&end)path([base,end],'#ffc777',7)
if(grip)dot(grip,10,'#ff8f46')
if(end)dot(end,7,'#ffe6b8')
}
if(objs[f].L1a)path(objs[f].L1a,'#ffc777',5,[6,9])
c.restore()
text('F'+String(f).padStart(3,'0')+'     '+t[f].toFixed(3)+' s',18,406,20)
text('G   黄绿色角色',330,406,17,'#bfea63');text('K   黑色角色',510,406,17,'#6cccec')
text('握点与器物',678,406,17,'#ffc777');text('＋  背景参照',832,406,17,'#b2bcc8')
text('VID-0001    /    24 fps',1068,406,17)
c.fillStyle='#314456';c.fillRect(0,366,1280,4);c.fillStyle='#bfea63';c.fillRect(0,366,1280*(f+1)/252,4)
}
const folder=dir+'render/'
fs.mkdirSync(folder,{recursive:true})
for(let f=0;f<252;f++){draw(f);fs.writeFileSync(folder+String(f).padStart(3,'0')+'.png',canvas.toBuffer('image/png'))}
const args=['-v','error','-framerate','24','-i',folder+'%03d.png','-i',m.source_relative,'-map','0:v','-map','1:a:0','-c:v','libx264','-threads','2','-crf','16','-pix_fmt','yuv420p','-c:a','copy','-movflags','+faststart','-y',out+'reconstruction.mp4']
run(ff,args)
const probe=JSON.parse(run(ff.replace('ffmpeg.exe','ffprobe.exe'),['-v','error','-show_entries','stream=codec_name,duration,nb_frames,width,height','-of','json',out+'reconstruction.mp4']))
const log={generator:'Codex / Node '+process.version,ffmpeg:m.method.ffmpeg,args,probe,sha256:hash(out+'reconstruction.mp4'),source_sha256:hash(m.source_relative),time:'原片按 PTS 读数，导出恒定 24 fps。视频 252 帧，音频沿用原片 AAC。',max_export_delta_ms:round(Math.max(...t.slice(0,252).map((v,i)=>Math.abs(v-i/24)*1000)),4),camera_valid:cam.filter(v=>v.xy).length}
dump('generation_log.json',log)
console.log(log.sha256,log.max_export_delta_ms)
