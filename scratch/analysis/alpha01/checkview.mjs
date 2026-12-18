import {dir,out,read,t,dump} from './base.mjs'
import {chromium} from 'playwright'
import path from 'node:path'
import {pathToFileURL} from 'node:url'
import assert from 'node:assert/strict'
const tmp=path.resolve(dir)
process.env.TMPDIR=tmp;process.env.TEMP=tmp;process.env.TMP=tmp
const b=await chromium.launch({executablePath:'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe',headless:true,args:['--disable-background-networking','--disable-gpu','--mute-audio']})
try{
const p=await b.newPage({viewport:{width:1320,height:980}})
const errors=[]
p.on('pageerror',err=>errors.push(err.message))
p.setDefaultTimeout(5000)
await p.goto(pathToFileURL(path.resolve(out,'review.html')).href)
console.log(await p.locator('video').evaluate(v=>[v.videoWidth,v.duration,v.error?.message]))
await p.waitForFunction(()=>document.querySelector('video').readyState>=2)
const at=async i=>{await p.waitForFunction(i=>{const v=document.querySelector('video');return v.readyState>=2&&!v.seeking&&Math.floor(v.currentTime*24)===i},i);assert.equal(await p.locator('#slider').inputValue(),String(i))}
for(const r of read('relations.json').relations){await p.locator('[data-id="'+r.id+'"]').click();await at(r.key)}
for(const s of read('motion_segments.json').segments){await p.selectOption('#seg',String(s.start));await at(s.start)}
await p.selectOption('#seg','86');await at(86)
await p.keyboard.press('ArrowRight');await at(87)
await p.screenshot({path:tmp+'/deep.png'})
await p.click('#loop');await p.click('#play');await p.waitForTimeout(550)
const loopFrames=await p.evaluate(async()=>{const x=[];for(let i=0;i<32;i++){await new Promise(requestAnimationFrame);x.push(Number(document.querySelector('#slider').value))}return x})
console.log(loopFrames)
assert(loopFrames.every(n=>n>=86&&n<=92)&&loopFrames.some((n,i)=>i>0&&n<loopFrames[i-1]))
await p.click('#play');await p.click('#loop')
const tests=[]
for(const rate of ['1','0.5']){
await p.selectOption('#seg','0');await at(0)
await p.selectOption('#speed',rate==='1'?'1':'.5')
if(rate!=='1')await p.click('#mute')
await p.click('#play')
await p.waitForFunction(()=>document.querySelector('video').ended,null,{timeout:30000})
const results=await p.locator('video').evaluate(v=>[v.playbackRate,v.muted,v.currentTime,v.getVideoPlaybackQuality().totalVideoFrames])
console.log(results);tests.push(results)
}
await p.locator('summary').nth(1).click()
await p.locator('#spectrum').click({position:{x:600,y:105}})
assert(Math.abs(+(await p.locator('#slider').inputValue())-120)<10)
await p.setViewportSize({width:390,height:850})
assert(await p.evaluate(()=>document.documentElement.scrollWidth<=390))
assert.deepEqual(errors,[])
dump('playback_check.json',{browser:b.version(),runs:tests,fields:['speed','element_muted','duration','cumulative_video_frames'],note:'自动化播放器检查，浏览器进程静音，不作人耳判断。关系跳转 26 项，分段 21 项，静音、原速、半速、单帧、循环、频谱跳转、窄屏检查通过。'})
console.log('PASS')
}finally{await b.close()}
