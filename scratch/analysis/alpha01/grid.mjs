import {createCanvas} from '@napi-rs/canvas'
import fs from 'node:fs'
import {dir,raw,seq} from './base.mjs'
const imgs=raw()
const tile=createCanvas(480,240),tc=tile.getContext('2d'),buf=tc.createImageData(480,240)
function grid(name,frames,w,cols,lines=1){
 const h=w/2,can=createCanvas(w*cols,h*Math.ceil(frames.length/cols)),ctx=can.getContext('2d')
 frames.forEach((f,i)=>{
 const rgb=imgs[f]
 for(let a=0,b=0;b<rgb.length;a+=4,b+=3){buf.data[a]=rgb[b];buf.data[a+1]=rgb[b+1];buf.data[a+2]=rgb[b+2];buf.data[a+3]=255}
 tc.putImageData(buf,0,0)
 ctx.save();ctx.translate(i%cols*w,Math.floor(i/cols)*h);ctx.drawImage(tile,0,0,w,h)
 if(lines){ctx.strokeStyle='#8ccfea45';ctx.lineWidth=1
 for(let x=0;x<w;x+=w/6)ctx.strokeRect(x,0,w/6,h)
 for(let y=0;y<h;y+=w/12)ctx.strokeRect(0,y,w,w/12)
 ctx.font='10px Arial';ctx.fillStyle='#a4c2d8'
 for(let a=40;a<240;a+=40)ctx.fillText(a,a*w/240+1,h-2)
 for(let a=20;a<120;a+=20)ctx.fillText(a,1,a*w/240+1)}
 ctx.font='bold 13px Arial';ctx.fillStyle='#fff';ctx.fillText('F'+f,21,13);ctx.restore()
 })
 fs.writeFileSync(dir+name+'.png',can.toBuffer('image/png'))
}
grid('sword',[28,31,33,36,37,40,44,46,49,52,53,56,60,63,70],480,3)
grid('close',[111,113,116,118,120,121,123,125,127,130,135,139,141,142,143,148,152,156],480,3)
grid('cord',[158,159,160,161,162,163,167,170,190,191,192,193,194,195,196,199,203,205],480,3)
