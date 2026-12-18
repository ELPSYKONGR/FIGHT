import {raw} from './base.mjs'
const frames=raw()
for(let f of [5,15,24,45,75,86,109,143,159,163,172,173,179,184,211,219,225]){
const rgb=frames[f]
let row='';for(let y=0;y<240;y+=4){let n=0;for(let x=0;x<480;x++){if(rgb[(y*480+x)*3]>8)n++}row+=n>50?'+':'-'}
let col='';for(let x=0;x<480;x+=4){let n=0;for(let y=0;y<240;y++){if(rgb[(y*480+x)*3]>8)n++}col+=n>20?'+':'-'}
let a=[];for(let i=0;i<rgb.length;i+=3){const [r,g,b]=[rgb[i],rgb[i+1],rgb[i+2]];if(b-r>7&&g-r<=6&&g-r>=-3&&b-g>6&&r>30&&b<145)a.push(i/3)}
console.log(f,row.search(/\+/)*4,(row.lastIndexOf('+')+1)*4,col.search(/\+/)*4,(col.lastIndexOf('+')+1)*4,a.length,Math.round(a.reduce((v,n)=>v+n%480,0)/a.length),Math.round(a.reduce((v,n)=>v+Math.floor(n/480),0)/a.length))
}
const frame=frames[24]
for(let y of [72,118,142,182])console.log(y,Array.from({length:22},(_,i)=>frame.subarray((y*480+175+i*10)*3,(y*480+175+i*10)*3+3).join('/')).join(' '))
