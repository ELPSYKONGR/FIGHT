import fs from 'node:fs'
import assert from 'node:assert/strict'
import {createHash} from 'node:crypto'
import {pathToFileURL} from 'node:url'
import path from 'node:path'
import {chromium} from 'playwright'
const out='reference/analysis/mov-output/01_阿尔法vs伞_BV1JZ4y1G742'
const read=p=>fs.readFileSync(out+'/'+p,'utf8')
const {segments,actions}=JSON.parse(read('motion_segments.json'))
const m=JSON.parse(read('metadata.json'))
assert.equal(createHash('sha256').update(fs.readFileSync(m.source_relative)).digest('hex'),m.sha256)
const rows=read('frame_metrics.csv').trim().split(/\r?\n/).slice(1).map(x=>x.split(','))
assert.equal(rows.length,252)
assert.equal(fs.readdirSync(out+'/frames').length,252)
assert.equal(segments.length,21)
assert.equal(actions.length,24)
assert.equal(m.peak_times_s.length,41)
const dt=new Set()
for(let f=0;f<252;f++){
const row=rows[f];assert.equal(+row[0],f);assert.equal(+row[1],m.video_pts_ticks[f]/16000)
if(f)dt.add((m.video_pts_ticks[f]-m.video_pts_ticks[f-1])/16)
assert.equal(+row[2],f===251?10.499:+rows[f+1][1])
assert.equal(segments.filter(s=>s.start<=f&&s.end>=f).length,1)
assert(fs.statSync(out+'/'+row[3]).size>100)
}
console.log('intervals',dt)
for(const x of read('analysis_summary.md').matchAll(/\]\(([^)]+)\)/g))assert(fs.existsSync(out+'/'+x[1]),x[1])
for(const s of segments) {
assert.equal(+rows[s.start][1],s.start_s);assert.equal(+rows[s.end][2],s.end_exclusive_s)
assert(s.key>=s.start&&s.key<=s.end);assert.equal(rows[s.key][3],s.image)
}
const tmp=path.resolve('scratch/analysis/alpha01')
process.env.TMPDIR=tmp;process.env.TEMP=tmp;process.env.TMP=tmp
const browser=await chromium.launch({executablePath:'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe',headless:true,args:['--disable-background-networking','--disable-gpu']})
try{
const p=await browser.newPage({viewport:{width:1200,height:855}})
p.setDefaultTimeout(4500)
const errors=[];p.on('pageerror',e=>errors.push(e.message))
await p.goto(pathToFileURL(out+'/index.html').href)
for(const [i,s] of segments.entries()){
await p.locator('aside button').nth(i).click()
assert.equal(await p.locator('#pic').getAttribute('src'),s.image)
await p.locator('#home').click()
assert.equal(await p.locator('#pos').inputValue(),String(s.start))
await p.locator('#key').click()
assert.equal(await p.locator('#pos').inputValue(),String(s.key))
}
await p.keyboard.press('ArrowLeft')
assert.equal(await p.locator('#pos').inputValue(),'225')
await p.locator('#play').click()
await p.waitForFunction(()=>Number(document.getElementById('pos').value)>226)
await p.locator('#play').click()
await p.locator('aside button').nth(15).click()
await p.locator('#pic').evaluate(img=>img.decode())
await p.screenshot({path:tmp+'/review.png'})
await p.setViewportSize({width:390,height:844})
assert(await p.evaluate(()=>document.documentElement.scrollWidth<=390))
assert.deepEqual(errors,[])
console.log('PASS source hash, timeline, frame files, report links, 21 jumps, play, step, mobile width')
}finally{await browser.close()}
