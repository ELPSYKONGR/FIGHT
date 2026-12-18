import fs from 'node:fs'
const out='reference/analysis/mov-output/01_阿尔法vs伞_BV1JZ4y1G742'
const {segments}=JSON.parse(fs.readFileSync(out+'/motion_segments.json'))
const m=JSON.parse(fs.readFileSync(out+'/metadata.json'))
const t=m.video_pts_ticks.map(x=>x/16000).concat(+m.probe.streams[0].duration)
fs.writeFileSync(out+'/index.html',`<!doctype html><html lang="zh-CN"><meta charset="utf-8">
<meta name="viewport" content="width=device-width,initial-scale=1">
<title>阿尔法 vs 伞 · 逐帧分析</title>
<style>
*{box-sizing:border-box}body{margin:0;background:#101619;color:#f0f4f6;font:15px/1.6 "Microsoft YaHei",sans-serif}main{margin:auto;max-width:1140px;padding:24px}header,footer,.tools,nav{display:flex;align-items:center;gap:12px;flex-wrap:wrap}header{justify-content:space-between;margin-bottom:20px}h1,h2,p{margin:0}h1{font-size:26px}h2{font-size:19px}small,a,#info{color:#a6c4cc}a{text-underline-offset:5px}article{display:grid;grid-template-columns:minmax(0,1fr) 305px;gap:22px}aside{max-height:690px;overflow:auto}button,select{font:inherit;cursor:pointer;background:#223137;color:inherit;border:none;border-radius:6px;padding:6px 13px}button:hover{background:#30474e}button.active,#play{background:#c4ee73;color:#161e16}aside button{display:flex;align-items:center;text-align:left;gap:12px;width:100%;margin-bottom:5px;padding:7px 10px}aside img{width:80px;display:block}aside span,output{font:13px/1.4 Consolas,monospace}#pic{width:100%;display:block;background:black;aspect-ratio:16/9}input{width:100%;margin:14px 0;accent-color:#c4ee73;cursor:pointer}output{margin-left:auto;font-size:16px;color:#c4ee73}section{margin:22px 0 14px}p{margin-top:7px}b{color:#c4ee73;font-size:13px;margin-right:10px}footer{font-size:13px;color:#a6c4cc}footer button{font-size:13px}nav{font-size:14px}@media(max-width:850px){article{display:block}aside{max-height:none;margin-top:20px}main{padding:14px}output{margin:0}}
</style>
<main><header><div><small>FLASHMANFIGHT　 /　 VID-0001　 /　 全片解析</small><h1>阿尔法 vs 伞</h1></div><nav><a href="review.html">重建与声音</a><a href="overview.png">关键帧总览</a><a href="analysis_summary.md">分析报告</a><a href="../../../mov/B站火柴人HyunsDojo/${m.video_name}">原片与声音</a><a href="../视频分析索引.xlsx">Excel 索引</a></nav></header>
<article><div><img id="pic" alt="当前帧"><input type="range" id="pos" aria-label="帧号" min="0" max="251">
<div class="tools"><button id="prev">← 前帧</button><button id="play">播放</button><button id="next">后帧 →</button>
<select id="rate" aria-label="播放速度"><option value=".25">¼ 倍速</option><option value=".5" selected>½ 倍速</option><option value="1">原速</option></select><output id="time"></output></div>
<section><h2 id="title"></h2><p><b>画面</b><span id="obs"></span></p><p><b>解读</b><span id="note"></span></p></section>
<footer><button id="home">本段起点</button><button id="key">代表帧</button>G 黄绿色角色　K 黑色角色　·　静音预览，方向键逐帧</footer>
</div><aside aria-label="时间分段"></aside></article></main>
<script>
const seg=${JSON.stringify(segments)}, t=${JSON.stringify(t)}
const el=id=>document.getElementById(id)
let frame=0,current,timer
const list=document.querySelector('aside')
const buttons=seg.map(s=>{
 const b=document.createElement('button')
 b.innerHTML='<img alt="" src="'+s.image+'"><div><span>'+s.id+'　F'+s.start+'–'+s.end+'</span><br>'+s.title+'</div>'
 b.onclick=()=>seek(s.key)
 list.append(b)
 return b
})
function show(n){
 frame=Math.max(0,Math.min(251,n))
 el('pic').src='frames/f'+String(frame+1).padStart(4,'0')+'.jpg'
 el('pos').value=frame
 el('time').textContent='F'+frame+' / 251　'+t[frame].toFixed(3)+' s'
 const i=seg.findIndex(s=>frame<=s.end)
 if(seg[i]===current)return
 current=seg[i]
 buttons.forEach((b,j)=>b.classList.toggle('active',i===j))
 const b=buttons[i],y=b.getBoundingClientRect().top-list.getBoundingClientRect().top
 if(y<0||y+b.offsetHeight>list.clientHeight)list.scrollTop+=y-list.clientHeight/2
 el('title').textContent=current.id+'　'+current.title+'　F'+current.start+'–'+current.end
 el('obs').textContent=current.visible
 el('note').textContent=current.note
}
function stop(){clearTimeout(timer);timer=null;el('play').textContent='播放'}
function seek(n){stop();show(n)}
function step(){
 timer=setTimeout(()=>{if(frame===251)return stop();show(frame+1);step()},1000*(t[frame+1]-t[frame])/el('rate').value)
}
el('play').onclick=()=>{if(timer)return stop();if(frame===251)show(0);el('play').textContent='暂停';step()}
el('prev').onclick=()=>seek(frame-1)
el('next').onclick=()=>seek(frame+1)
el('pos').oninput=e=>seek(+e.target.value)
el('home').onclick=()=>seek(current.start)
el('key').onclick=()=>seek(current.key)
document.onkeydown=e=>{if(e.target.tagName==='SELECT')return
 if(['ArrowLeft','ArrowRight'].includes(e.key)){e.preventDefault();seek(frame+(e.key==='ArrowLeft'?-1:1))}}
show(12)
</script></html>`)
