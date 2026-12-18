import {out,m,dump,read,t,motion,round} from './base.mjs'
const relations=read('relations.json').relations,anchors=read('anchors.json').anchors,poses=read('poses.json').frames,rig=read('rig_study.json').cases
const counts=poses.map(r=>['G','K'].map(id=>Object.values(r[id].screen).filter(Boolean).length))
const details=read('quality.json'),events=read('events.json').timeline.filter(v=>v.layer==='视觉重音')
dump('review.html',`<!DOCTYPE html><html lang="zh-CN"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>阿尔法 vs 伞 · 原画与重建</title>
<style>
*{box-sizing:border-box}body{margin:0;background:#0a1117;color:#e2ebee;font:15px/1.6 "Microsoft YaHei",sans-serif}
main{max-width:1280px;margin:auto;padding:20px}header,nav,.bar,footer{display:flex;align-items:center;gap:10px;flex-wrap:wrap}
header{justify-content:space-between;margin-bottom:14px}h1{font-size:25px;margin:0}h2{font-size:17px;margin:8px 0}
a,small,#data{color:#9dbccb}a{text-underline-offset:5px}video{display:block;width:100%;aspect-ratio:1280/432;background:#000;border-radius:7px}
button,select{border:0;border-radius:6px;padding:7px 11px;background:#233541;color:#e3ecf0;font:inherit;cursor:pointer}
button:hover{background:#335363}button.on,#play{color:#10191b;background:#bde977}button.on small{color:#264022}
input{width:100%;accent-color:#bde977;cursor:pointer}output{margin-left:auto;color:#bde977;font:16px Consolas}
article{display:grid;grid-template-columns:1.2fr 1fr 1fr;gap:20px;margin-top:14px}
article div{border-top:1px solid #476575;padding:2px 0 10px}p{margin:2px 0}#spectrum{position:relative;cursor:crosshair}img{display:block;width:100%}
#cursor{position:absolute;top:9%;bottom:8%;width:2px;background:#fff;pointer-events:none}
#rel{display:grid;grid-template-columns:repeat(auto-fill,minmax(170px,1fr));gap:6px}#rel button{text-align:left}footer{margin:20px 0;color:#abc4cd}
@media(max-width:800px){main{padding:10px}article{display:block}output{margin:0}select{max-width:100%}h1{font-size:21px}}
</style><main>
<header><div><small>VID-0001　 /　 252 帧　 /　 镜头、角色与声音</small><h1>阿尔法 vs 伞 · 原画与重建</h1></div><nav><a href="index.html">原片逐帧</a><a href="analysis_summary.md">报告</a><a href="reconstruction.mp4">对照视频</a><a href="../视频分析索引.xlsx">Excel</a></nav></header>
<video src="reconstruction.mp4" playsinline preload="auto"></video>
<input id="slider" type="range" min="0" max="251" value="0" aria-label="帧号">
<div class="bar"><button id="prev">←</button><button id="play">播放</button><button id="next">→</button><select id="speed" aria-label="播放速度"><option value="1">原速</option><option value=".5">½ 倍速</option><option value=".25">¼ 倍速</option></select>
<button id="mute">静音</button><button id="loop">循环本段</button><select id="seg" aria-label="时间分段"></select><output id="time"></output></div>
<section aria-label="剧本与交互复看" style="margin-top:16px">
<div class="bar"><label for="story">剧本与交互</label>
<select id="story">
<option value="">选择回合循环复看</option>
<option value="1" data-start="0" data-end="36" data-question="拿掉第一次闪光，靠哪两个动作还能看出交手将至？">1　开场与试探 · F0–36</option>
<option value="2" data-start="37" data-end="60" data-question="先看黑方。哪一帧开始，原本后撤的人反而在缩短距离？">2　低姿转反扑 · F37–60</option>
<option value="3" data-start="61" data-end="92" data-question="两人贴得最近时，手和脚还在做什么？分开前谁先改变高度？">3　相持与分离 · F61–92</option>
<option value="4" data-start="93" data-end="142" data-question="为什么连续横闪之后，画面焦点会转到右边那把伞？">4　远近转换 · F93–142</option>
<option value="5" data-start="143" data-end="172" data-question="在伞面遮住画面前记住双方的位置。重新出现时先认出了谁？">5　遮挡换边 · F143–172</option>
<option value="6" data-start="173" data-end="183" data-question="右边已经压低时，左边的腿收到身体下面了吗？">6　错开恢复 · F173–183</option>
<option value="7" data-start="184" data-end="205" data-question="两人仍隔得很远，什么东西先穿过中间的空白？">7　远距离再接触 · F184–205</option>
<option value="8" data-start="206" data-end="251" data-question="切黑前最后能确认的变化是什么？哪些结果仍然没有给出？">8　未决收尾 · F206–251</option>
</select>
<a href="剧本与交互拆解.md">回合拆解与原创改写</a></div>
<p id="question" aria-live="polite" style="color:#bde977;margin-top:6px"></p>
</section>
<article><div><h2 id="name"></h2><p id="desc"></p><small id="data"></small></div><div><h2>关系与结果</h2><p id="event"></p><small id="limit"></small></div><div><h2>最近画面重音与声音候选</h2><p id="aud"></p><small>正数为声音较晚。超过 ±1 帧不作同步配对。</small></div></article>
<details open><summary>26 个关系事件 · 点击跳转到代表帧</summary><section id="rel"></section></details>
<details><summary>频谱与声音变化 · 点击定位</summary><div id="spectrum"><img src="spectrum.png" alt="频谱及频谱变化曲线"><i id="cursor"></i></div><small>绿色竖线标记画面，橙色标记频谱变化候选。音频比视频长约 42 ms。</small></details>
<footer>淡色轮廓可能混入伞面与拖影。缺测关节不连线，虚线只表示头髋方向。<a href="contours.png">轮廓图</a><a href="comparison.png">重建对照图</a><a href="rig_study.json">项目骨架试算</a></footer>
</main><script>
const segments=${JSON.stringify(motion.segments)},relations=${JSON.stringify(relations)},anchors=${JSON.stringify(anchors)},counts=${JSON.stringify(counts)},pts=${JSON.stringify(t)}
const $=id=>document.getElementById(id),v=document.querySelector('video')
let f=-1,loop=null
function show(n){
 n=Math.max(0,Math.min(251,n))
 if(n===f)return
 f=n
 const s=segments.find(s=>n<=s.end),rs=relations.filter(e=>e.start<=n&&n<=e.end)
 $('slider').value=n;$('time').textContent='F'+n+' / 251    '+pts[n].toFixed(3)+' s'
 $('seg').value=s.start;$('name').textContent=s.id+' · '+s.title;$('desc').textContent=s.visible
 $('data').textContent='关节点数　G '+counts[n][0]+'/11　K '+counts[n][1]+'/11'
 $('event').textContent=rs.map(e=>e.result).join('。')||'本帧无关系事件'
 $('limit').textContent=rs.map(e=>e.limit).join('。')||s.note
 for(const b of $('rel').children)b.classList.toggle('on',rs.some(e=>e.id===b.dataset.id))
 const a=anchors.reduce((a,b)=>Math.abs(a.f-f)<Math.abs(b.f-f)?a:b)
 const signed=x=>(x>0?'+':'')+x+' ms'
 $('aud').textContent='F'+a.f+'　频谱变化 '+signed(a.flux_delta_ms)+'　音量峰 '+signed(a.rms_delta_ms)
 $('cursor').style.left=(4+93.75*pts[n]/10.541202)+'%'
}
function go(n){v.pause();show(n);v.currentTime=(f+.25)/24
 if(loop&&(f<loop.start||f>loop.end))toggleLoop()}
function setLoop(range,story=null){
 loop=range
 $('loop').classList.toggle('on',!!loop)
 $('loop').textContent=story?'退出回合循环':loop?'退出本段循环':'循环本段'
 $('story').value=story?.value??''
 $('question').textContent=story?.dataset.question??''
}
function toggleLoop(){setLoop(loop?null:segments.find(s=>f<=s.end))}
function selectStory(){
 const option=$('story').selectedOptions[0]
 if(!option?.value){setLoop(null);return}
 const range={start:Number(option.dataset.start),end:Number(option.dataset.end)}
 setLoop(range,option)
 go(range.start)
}
$('story').onchange=selectStory
for(const s of segments)$('seg').add(new Option(s.id+'　'+s.title,s.start))
for(const r of relations){let b=document.createElement('button');b.dataset.id=r.id;b.innerHTML='<small>'+r.id+'　F'+r.start+'–'+r.end+'</small><br>'+r.type;b.onclick=()=>go(r.key);$('rel').append(b)}
$('prev').onclick=()=>go(f-1);$('next').onclick=()=>go(f+1)
$('slider').oninput=e=>go(+e.target.value);$('seg').onchange=e=>go(+e.target.value)
$('speed').onchange=e=>v.playbackRate=+e.target.value
$('mute').onclick=()=>{v.muted=!v.muted;$('mute').textContent=v.muted?'开启声音':'静音'}
$('loop').onclick=toggleLoop
$('play').onclick=()=>{if(v.paused){if(v.ended)go(loop?.start??0);v.play()}else v.pause()}
v.onplay=()=>{$('play').textContent='暂停';requestAnimationFrame(tick)}
v.onpause=()=>$('play').textContent='播放'
function tick(){if(v.paused)return
let n=Math.floor(v.currentTime*24+1e-5)
if(loop&&n>loop.end){v.currentTime=loop.start/24;n=loop.start}
show(n);requestAnimationFrame(tick)}
document.onkeydown=e=>{if(e.target.tagName==='SELECT')return
if(e.key==='ArrowLeft'||e.key==='ArrowRight'){e.preventDefault();go(f+(e.key==='ArrowLeft'?-1:1))}}
$('spectrum').onclick=e=>{const r=$('spectrum').getBoundingClientRect();go(Math.floor(((e.clientX-r.left)/r.width-.04)/.9375*10.541202*24))}
show(0)
v.onended=()=>{if(loop){v.currentTime=loop.start/24;v.play()}}
function startReview(){
 if(f!==0)return
 const chapter=new URLSearchParams(location.hash.slice(1)).get('story')
 $('story').value=chapter??''
 if($('story').value)selectStory()
 else{$('story').value='';go(87)}
}
if(v.readyState>=1)startReview()
else v.onloadedmetadata=startReview
</script></html>`)
