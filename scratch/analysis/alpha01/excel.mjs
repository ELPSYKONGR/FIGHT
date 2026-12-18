import {Workbook,SpreadsheetFile,FileBlob} from '@oai/artifact-tool'
import fs from 'node:fs'
const out='reference/analysis/mov-output/01_阿尔法vs伞_BV1JZ4y1G742'
const dest='reference/analysis/mov-output/视频分析索引.xlsx'
const dir='scratch/analysis/alpha01/'
const m=JSON.parse(fs.readFileSync(out+'/metadata.json'))
const {segments,actions}=JSON.parse(fs.readFileSync(out+'/motion_segments.json'))
const json=n=>JSON.parse(fs.readFileSync(out+'/'+n+'.json'))
const {relations}=json('relations'),{anchors}=json('anchors'),{cases}=json('rig_study')
const [v,a]=m.probe.streams, wb=Workbook.create(), checks=[]
const c=i=>String.fromCharCode(65+i)
function sheet(name,tag,color,title,subtitle,headers,rows,widths,height,span){
const s=wb.worksheets.add(name), end=c(headers.length-1), n=rows.length+4
s.showGridLines=false;s.tabColor=color
for(const [i,px] of widths.entries())s.getRange(c(i)+'1:'+c(i)+n).format.columnWidthPx=px
for(const [i,txt] of [title,subtitle].entries()){
const r=s.getRange('A'+(i+1)+':'+span+(i+1));r.merge();s.getRange('A'+(i+1)).values=[[txt]]
r.format={fill:i?'#E5EEF4':color,font:{name:'Microsoft YaHei',size:i?10:15,bold:!i,color:i?'#28465B':'#FFFFFF'},horizontalAlignment:'left',verticalAlignment:'center',rowHeightPx:i?32:43}
}
s.getRange('A3').format.rowHeightPx=8
const range='A4:'+end+n
s.getRange(range).values=[headers,...rows]
const table=s.tables.add(range,true,tag)
table.style='TableStyleLight1';table.showFilterButton=true
s.getRange('A4:'+end+'4').format={fill:color,font:{name:'Microsoft YaHei',size:10,bold:true,color:'#FFFFFF'},rowHeightPx:34,verticalAlignment:'center',horizontalAlignment:'center'}
s.getRange('A5:'+end+n).format={font:{name:'Microsoft YaHei',size:10,color:'#19374C'},wrapText:true,rowHeightPx:height,verticalAlignment:'center',horizontalAlignment:'left'}
for(let i=5;i<=n;i++)s.getRange('A'+i+':'+end+i).format.fill=i%2?'#F0F6F7':'#FFFFFF'
s.getRange('A5:A'+n).format.font={bold:true,color:color,size:10}
s.freezePanes.freezeRows(4);checks.push({s,range,span,n,headers,rows})
return s
}
const id=m.id
const main=sheet('视频索引','VideoIndex','#153854','  FlashManFight    /    参考视频索引     1.0','  每部视频一行。原片和结果路径均从仓库根目录开始。新增前按 SHA-256 查重。',['视频 ID','视频名称','原片相对路径','分析状态','分析输出目录','分析日期','BV 号','视频秒数','容器秒数','标称 FPS','平均 FPS','总帧数','分辨率','视频编码','音频','SHA-256'],[[id,m.video_name,m.source_relative,'解析完成',out,Date.parse(m.analysis_date)/86400000+25569,m.bv,+v.duration,+m.probe.format.duration,24,252/+v.duration,+v.nb_frames,v.width+'×'+v.height,v.codec_name.toUpperCase(),a.codec_name.toUpperCase()+' / '+a.sample_rate+' Hz / 双声道',m.sha256]],[116,238,325,125,302,125,155,105,105,100,107,91,122,101,180,295],86,'E')
main.getRange('D5').format.fill='#C4EFDD'
main.getRange('D5:D504').dataValidation={rule:{type:'list',values:['待解析','解析中','初析完成','解析完成','已复核','需返工']}}
main.getRange('F5').setNumberFormat('yyyy-mm-dd')
main.getRange('H5:I5').setNumberFormat('0.000000')
main.getRange('K5').setNumberFormat('0.0000')
const seg=sheet('时间分段','VideoSegments','#006D68','  01    /    画面时间轴','  F0 是首帧。结束帧包含在段内，结束秒不含在段内。G 为黄绿色角色，K 为黑色角色。',['视频 ID','段号','分段','起始帧','结束帧','代表帧','起始秒','结束秒','画面证据 L1','解读与限制','代表帧路径'],segments.map(s=>[id,s.id,s.title,s.start,s.end,s.key,s.start_s,s.end_exclusive_s,s.visible,s.note,s.image]),[111,75,165,85,85,85,89,89,371,330,188],68,'I')
seg.getRange('G5:H25').setNumberFormat('0.000')
sheet('单人动作','SoloMotions','#335580','  02    /    单人动作拆分','  各列记录原片帧号。可按角色筛选，区间允许重叠。目标意图未确认，动作解释待复核。',['视频 ID',...Object.keys(actions[0])],actions.map(row=>[id,...Object.values(row)]),[110,82,142,135,97,95,141,182,169,156,158,122,91],58,'I')
sheet('分析记录','AnalysisLog','#74472D','  03    /    分析记录与待核事项','  结果路径以对应视频的分析输出目录为起点。每次复核追加记录并保留旧结论。',['视频 ID','阶段','证据','结果路径','结果与待核事项','状态','执行者','日期'],[
['媒体登记','L0','metadata.json','音视频均从 0 秒起，时间戳单调递增。','已核对'],
['逐帧测量','L0 / L1','frame_metrics.csv','252 帧，F0 对应 frames/f0001.jpg。','已核对'],
['画面概览','L1','overview.png','20 帧带帧号和原始显示时间。','已核对'],
['片段标注','L1–L3','motion_segments.json','首轮 21 段与 6 个单人动作，F160–162 遮挡路径未知。','已扩展'],
['动作与镜头','L1–L3','analysis_summary.md','F86–88 比较背景位移，F173–184 分开核对支撑。','已扩展'],
['声音锚点','L0 / L2','audio_5ms.csv','41 个候选峰。F120、172 优先试听。','已扩展'],
['逐帧查看','L1–L3','index.html','原片缩略帧，可逐帧和分段查看。','已核对'],
['全片拆分','L1–L3','motion_segments.json','修订至 24 个动作。F179–180 手离底边，伞尖靠近底边。','解析完成'],
['动作关系','L1–L3','relations.json','26 个关系事件。F195 仍见点状线与锥形物连接。','解析完成'],
['关节估读','L2','poses.json','G 74 帧、K 33 帧有肢体标注，缺测项留空。','解析完成'],
['器物与握点','L2','objects.json','长刃 100 帧、伞或线端 103 帧。弧面单独处理。','解析完成'],
['相对位移','L2','tracks.json','G 199 帧，K 186 帧有背景校正髋点。','解析完成'],
['镜头','L2','camera.json','202 帧有背景估计，低置信区域留空。','解析完成'],
['频谱','L0 / L2','anchors.json','32 个画面时点，对比频谱变化和音量峰。','解析完成'],
['二维重建','L2','reconstruction.mp4','原画与分析轨并排，252 帧，保留声音。','已生成'],
['项目骨架','L2','rig_study.json','标准骨长、两种映射，对照 60 和 120 Hz。','试算完成'],
['结果筛选','L2 / L3','review.json','保留参考，不直接入库。没有人工签核。','解析完成'],
['重建复核页','L1–L3','review.html','逐帧、原速、慢速、静音、单段循环与频谱跳转。','已生成']
].map(r=>[id,...r,'Codex',m.analysis_date]),[112,132,97,222,377,110,99,118],53,'F')
sheet('关系事件','Interactions','#046A6B','  04    /    关系事件','  按角色与器物 ID 过滤。帧区间两端包含，语义为候选。',['视频 ID','事件','类型','参与对象','起始帧','结束帧','代表帧','结果','证据边界'],relations.map(r=>[id,r.id,r.type,r.actors.join(' '),r.start,r.end,r.key,r.result,r.limit]),[114,76,148,167,86,86,88,288,300],56,'H')
sheet('音画锚点','Sounds','#364F81','  05    /    音画偏移','  正值表示声音晚于画面。最后一列仅指频谱变化，最近峰不证明因果。',['视频 ID','画面帧','显示秒','频谱峰秒','频谱差 ms','音量峰秒','音量差 ms','配对筛选'],anchors.map(r=>[id,r.f,r.s,r.flux_peak_s,r.flux_delta_ms,r.rms_peak_s,r.rms_delta_ms,r.match]),[119,94,109,115,125,115,126,218],36,'H')
sheet('骨架试算','RigSamples','#69492C','  06    /    工程标准骨长试算','  偏差均为项目单位。有效数仅计全关节样本。比例 0.80 按头径，0.52 按伸腿长度估算。',['视频 ID','动作','角色','采样 Hz','缩放','总样本','有效数','最大头偏差','最大髋偏差','最大骨长误差'],cases.map(r=>[id,r.clip,r.actor,r.hz,r.scale,r.samples_total,r.valid,r.peak_head,r.peak_hip,r.peak_bone]),[116,149,82,98,79,91,87,129,128,153],42,'J').getRange('J5:J16').setNumberFormat('0.000000')
sheet('字段说明','FieldGuide','#44566D','  07    /    维护说明','  在表格末行下方追加数据。每个视频 ID 只登记一次，分段、动作和复核记录共用这个 ID。',['字段','含义','填写方法'],[
['视频 ID','稳定标识','从 VID-0001 开始递增。重命名时保留编号并更新路径。'],
['视频名称 / BV 号','文件名与来源线索','保留完整扩展名。BV 号从文件名提取，来源不明时留空。'],
['路径','使用正斜杠 /','索引从仓库根目录开始。时间分段及分析记录中的文件相对该行视频的输出目录。'],
['分析状态','解析完成与人工复核分开','依次使用待解析、解析中、初析完成、解析完成、已复核。需修订时标为需返工。'],
['帧与秒','帧号从 0 开始','用视频显示时间戳。F0 对应 f0001.jpg。单人动作区间以帧为单位。'],
['角色与未知项','G 黄绿色，K 黑色','仅适用于 VID-0001。unknown 表示暂时无法从画面确定。'],
['证据等级','参见分析规则 1.0','L0 媒体事实，L1 可见画面，L2 连帧推断，L3 动作语义，L4 作者解释。'],
['SHA-256','完整原片的内容摘要','同哈希先检查是否为同一文件的副本。替换视频内容须重新核验时序。']
],[195,263,550],51,'C')
wb.recalculate()
console.log((await wb.inspect({kind:'region',sheetId:main.name,range:'A4:D5',maxChars:340})).ndjson)
console.log((await wb.inspect({kind:'match',searchTerm:'#REF!|#VALUE!|#DIV/0!|#NAME\\?|#N/A',options:{useRegex:true,maxResults:5}})).ndjson)
for(const [i,{s,span,n}] of checks.entries()){
const img=await wb.render({sheetName:s.name,range:'A1:'+span+Math.min(n,8),format:'png',scale:1})
fs.writeFileSync(dir+'view'+i+'.png',new Uint8Array(await img.arrayBuffer()))
}
await (await SpreadsheetFile.exportXlsx(wb)).save(dir+'index.xlsx')
const back=await SpreadsheetFile.importXlsx(await FileBlob.load(dir+'index.xlsx'))
for(const {s,range,headers,rows} of checks){
const loaded=back.worksheets.getItem(s.name).getRange(range).values
for(const [i,row] of [headers,...rows].entries())for(const [j,v] of row.entries()){
const x=loaded[i][j]
if(x!==v&&!(typeof v==='number'&&Math.abs(x-v)<1e-8))throw Error(JSON.stringify([i,j,x,v]))
}
console.log(s.name,loaded.length-1)
}
fs.copyFileSync(dir+'index.xlsx',dest)
