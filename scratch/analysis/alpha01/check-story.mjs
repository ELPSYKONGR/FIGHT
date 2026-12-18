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
const source=pathToFileURL(path.resolve(out,'review.html')).href
const chapters=[["开场与试探",0,36,"拿掉第一次闪光，靠哪两个动作还能看出交手将至？"],["低姿转反扑",37,60,"先看黑方。哪一帧开始，原本后撤的人反而在缩短距离？"],["相持与分离",61,92,"两人贴得最近时，手和脚还在做什么？分开前谁先改变高度？"],["远近转换",93,142,"为什么连续横闪之后，画面焦点会转到右边那把伞？"],["遮挡换边",143,172,"在伞面遮住画面前记住双方的位置。重新出现时先认出了谁？"],["错开恢复",173,183,"右边已经压低时，左边的腿收到身体下面了吗？"],["远距离再接触",184,205,"两人仍隔得很远，什么东西先穿过中间的空白？"],["未决收尾",206,251,"切黑前最后能确认的变化是什么？哪些结果仍然没有给出？"]]
for(const [j,[title,start,end,q]] of chapters.entries()){
 const page=await b.newPage({viewport:{width:390,height:850}})
 page.on('pageerror',e=>errors.push(e.message))
 page.setDefaultTimeout(4500)
 await page.goto(source+'#story='+(j+1))
 await page.waitForFunction(start=>document.querySelector('#slider').value===String(start)&&document.querySelector('video').readyState>=2&&!document.querySelector('video').seeking,start)
 assert.equal(await page.locator('#question').textContent(),q)
 assert.equal(await page.locator('#story').inputValue(),String(j+1))
 assert(await page.evaluate(()=>document.documentElement.scrollWidth<=390),'Overflow '+title)
 await page.close()
}
await p.goto(source)
await at(87)
for(const [j,[title,start,end,q]] of chapters.entries()){
 await p.selectOption('#story',String(j+1))
 await at(start)
 await p.click('#play')
 await p.waitForFunction(([start,end])=>{
 const n=+document.querySelector('#slider').value
 if(n<start||n>end)throw new Error('outside '+start+'-'+end+' at '+n)
 const prev=window.__last
 window.__last=n
 if(prev>n&&prev>end-6){window.__last=0;return true}
 return false
 },[start,end])
 await p.click('#play')
 await p.click('#loop')
 assert.equal(await p.locator('#story').inputValue(),'')
 console.log('PASS',title,start,end)
}
await p.selectOption('#story','3')
await at(61)
await p.screenshot({path:tmp+'/story-check.png'})
await p.selectOption('#seg','0')
await at(0)
assert.equal(await p.locator('#story').inputValue(),'')
assert.deepEqual(errors,[])
}finally{await b.close()}
