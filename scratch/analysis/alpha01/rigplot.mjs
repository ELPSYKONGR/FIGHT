import {read,round,out,dump} from './base.mjs'
import {createCanvas} from '@napi-rs/canvas'
import fs from 'node:fs'
const runs=read('rig_study.json').cases,src=read('samples.json').samples
const can=createCanvas(1420,950),c=can.getContext('2d')
c.fillStyle='#101923';c.fillRect(0,0,1420,950)
const text=(s,x,y,color='#dfebf3',size=20)=>{c.fillStyle=color;c.font=size+'px "Microsoft YaHei"';c.fillText(s,x,y)}
text('项目骨架试算   /   原画估读与标准骨长',35,46,'#f1f6fb',30)
text('同一帧、同一髋部参照。两种比例均换回参考画面单位。后两列虚线为原画，实线为求解结果，圆圈只标头部中心。',35,82,'#a4baca',18)
for(const [j,s] of ['原画估读','按头径缩放   × 0.80','按伸腿长度缩放   × 0.52'].entries())text(s,45+462*j,132,['#bde979','#ffbf70','#69d8ef'][j],22)
const names=['Head','Chest','Hip','ElbowA','WristA','ElbowB','WristB','KneeA','FootA','KneeB','FootB']
const map=[4,2,0,11,12,19,20,6,8,14,16]
const lines=[[0,1,2],[1,3,4],[1,5,6],[2,7,8],[2,9,10]]
function draw(points,color,dashed=false){
 c.strokeStyle=color;c.lineWidth=dashed?2:6;c.lineJoin='round';c.lineCap='round';c.setLineDash(dashed?[5,6]:[])
 for(const line of lines){c.beginPath();for(const [j,i]of line.entries())j?c.lineTo(...points[i]):c.moveTo(...points[i]);c.stroke()}
 c.beginPath();c.arc(...points[0],dashed?12:13,0,2*Math.PI);c.stroke()
 c.setLineDash([])
}
const groups=[['伸腿保持',5],['下落压低',25],['翻身恢复',40]]
for(const [i,[label,j]] of groups.entries()){
const smp=src.find(s=>s.rate===120&&s.window===label),r=smp.rows[j],rel=names.map(k=>r.local[k]),origin=[smp.rows[0].hip[0],i===0?375.22:385]
for(const [col,factor] of [0,.8,.52].entries()){
const top=148+i*260,left=30+col*462
c.fillStyle='#1a2a38';c.fillRect(left,top,451,249)
c.save();c.translate(left+200,top+(i===1?92:118));c.scale(.55,.55)
const run=runs.find(x=>x.clip===label&&x.hz===120&&x.scale===factor)
const fit=run?.frames.find(x=>x.j===j)
if(!col)draw(rel,'#bde979')
else{
const pts=map.map(k=>[fit.xyz[k][0]/factor+origin[0]-r.hip[0],-fit.xyz[k][1]/factor+origin[1]-r.hip[1]])
draw(rel,'#90a2ae',true);draw(pts,col===1?'#ffbf70':'#69d8ef')
}
c.restore()
text(col===0?smp.id+'  '+label+'   '+r.source_s.toFixed(3)+' s':'髋偏差 '+fit.hip_error.toFixed(2)+'   ·   骨长误差 '+fit.bone_error.toFixed(3),left+14,top+231,'#aec4d4',16)
}
}
fs.writeFileSync(out+'rig_comparison.png',can.toBuffer('image/png'))
