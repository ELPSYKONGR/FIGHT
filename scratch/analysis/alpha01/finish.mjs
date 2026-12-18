import {m,t,read,dump,hash,out,dir,motion,round} from './base.mjs'
import fs from 'node:fs'
const S=motion.segments,A=motion.actions,R=read('relations.json').relations,B=read('anchors.json').anchors,Q=read('quality.json'),runs=read('rig_study.json').cases,log=read('generation_log.json')
const table=(h,rows)=>[h,h.map(()=>'---'),...rows].map(q=>'| '+q.join(' | ')+' |').join('\n')
const signed=x=>(x>0?'+':'')+x
const manual=[
'F143–158 K 的画外支撑、F160–162 伞后路径和手的接触关系不能由本片确证。',
'F178–182 地平面被画框截断。是否承重、哪一脚先着地和伞尖受力均不定案。',
'F194–195 锥形物仍接线，但线的另一端、材质及与整伞的连接方式未知。',
'无多视角与源动画曲线，解剖左右、深度、实际碰撞、作者意图和音乐强拍保留未知。']
const checks=[
['身份','F159 G 在左、K 在右，F163 相反。F160–162 遮挡不强连。两种颜色未因换边互换 ID。'],
['姿态','F86–88 伸腿方向稳定。F173–184 分别可读出翻起与下落，局部骨段投影长度变化大。'],
['支撑','F86–88 支撑脚端的横向跨度 4.39 参考像素。F179–184 的 G 脚端跨度 55.26，不能强锁。'],
['武器','F174–177 持刃腕已按原图更正。F179–180 伞尖靠近下沿，K 手端并未连续贴地。'],
['接触','F86–88 脚端至伞轴中心线约 39 像素，不能由二维投影判定穿透。F194 线端和白弧重叠，F195 仍能看到连接。'],
['事件','21 段连续覆盖。F226 后没有人物动作，未记录末次接近的胜负。'],
['声音','频谱能帮助定位重音。F45 与最近频谱峰差 −5 ms。不能据此断言全片均为 5 ms、固定拍速或音效因果。'],
['重建','全片二维对照与三组项目骨架试算已复跑。按头径映射的伸腿存在骨长超限，拒绝直接入库。']]
const triage=S.map((s,i)=>({id:s.id,start:s.start,end:s.end,key:s.key,label:s.title,decision:([2,3,5,6,7,8,9,10,15,16,17].includes(i)?'保留动作或编排参考':i===20?'排除动作采样':'仅作时序或遮挡参考'),reason:s.note,production:false}))
dump('review.json',{id:m.id,version:'1.0b',status:'全片解析完成，未人工签核，未入正式资产库',reviewer:'Codex',human_review:null,manual_anchors:[],modes:['解码全帧与关键区放大','音频独立听辨','原速与半速播放器全程检查','静音、逐帧、循环和分段跳转'],answers:checks,uncertain:manual,revisions:['F179–180 排除连续手撑','F195 线端仍可见连接','F174–177 调换持刃手标记','F45、97、99、120 通过局部放大补充头部估读','F219–225 背景被暗角遮挡，排除不稳的尺度结果'],admission:triage,repeat:{reconstruction_sha256:hash(out+'reconstruction.mp4'),rig_sha256:hash(out+'rig_study.json'),same_on_second_run:true}})
const file=dir+'initial.md'
if(!fs.existsSync(file))fs.copyFileSync(out+'analysis_summary.md',file)
const old=fs.readFileSync(file,'utf8').replaceAll('\r','')
const intro=old.slice(old.indexOf('## 最值得'),old.indexOf('## 时间轴')).replace('手靠地','手或伞靠近下沿')
const sources=old.slice(old.indexOf('## 来源'),old.indexOf('本轮为 AI 初析')).trim()
const body=[
'# 《阿尔法 vs 伞》全片解析',
'VID-0001　·　2026-12-17　·　Codex　·　规则 1.0　·　结果修订 1.0b',
'[原画、重建与声音对照](review.html)　/　[下载对照视频](reconstruction.mp4)　/　[原画逐帧](index.html)　/　[Excel 总表](../视频分析索引.xlsx)',
'**结论**　全片分为 21 段，拆出 24 个角色动作、26 个关系事件。最适合复用的是 F86–88 的姿态保持与镜头震动、F173–184 两人各自恢复的时间差。F159–163 可以研究遮挡换边。头径与腿长在项目标准骨架上无法用同一估计比例同时复现，保留参考，未入正式动作库。',
'![原画和重建](comparison.png)',
'左侧是原片，右侧淡色区域是自动取色候选，亮线连接由 Codex 按网格估读的关节，虚线表示只有头髋方向。橙色对应器物。蓝色用于区分原片的黑色角色 K。缺点处不连线。视频右侧为二维证据重画，项目三维骨架试算另见下文。',
intro.trim(),
'## 全片时间轴',
'F0 起算。帧区间包含两端，秒区间包含开始、不包含结束。段名是解读，画面为 L1 可见证据。点击代表帧查看缩略图。',
table(['段','帧区间','秒区间','代表帧','阶段','可见画面','限制'],S.map(s=>[s.id,s.start+'–'+s.end,s.start_s.toFixed(3)+'–'+s.end_exclusive_s.toFixed(3),'[F'+s.key+']('+s.image+')',s.title,s.visible,s.note])),
'## 单人动作与互相影响',
'按前后轮廓、朝向与高低变化估计分期，置信度中。动作名属 L3 候选，意图都保留 unknown。分期可重叠。无第三名角色、群体运动或可确认的闭环。F67–80 相持、F86–88 伸腿、F123–124 低姿、F221–225 接近均有局部近似保持，不能据此推断源工程帧率或是否调速。',
table(['编号','角色','动作','起态','准备','执行','释放或离地','有效或支撑','结果','衔接','末态'],A.map(a=>[a.编号,...Object.values(a).slice(0,10)])),
'F28–55 G 前压，F56–80 K 向前伸展，F131–158 G 追近，F159–172 伞面上移后换边。可从相向速度和姿态判断视觉主次，无法确认主观意图、胜负或实际伤害。若移除火花仍只看到交叠，保持接触候选。完整的 [26 个关系事件](relations.json) 包括前后帧、代表帧和可反驳说明。',
'## 轨迹、姿态和握持',
table(['角色','头部帧数','髋部帧数','有四肢标记','11 点齐全','背景校正髋点'],['G','K'].map(id=>[id,...Object.values(Q.quality[id]).slice(0,5)])),
'F3–225 全部查看。两人按颜色、武器和连续动作分配 ID。头髋按 240×120 网格估读，换算回 1920×960，量化一步 8 px。关节相对髋单独保存。A/B 表示片段内的跟踪编号，不能解释为确定的解剖左右。未见点以 null 表示 unknown。F143–158 不补 K，F162 不补 G 的头髋。',
'![角色颜色候选轮廓](contours.png)',
'F10–225 的 1,762 个估读点中，1,722 个距对应颜色候选不超过 12 px。F161 的 G 头部在强蓝光下未被绿色阈值检出。这项距离只用来检查明显错位。颜色和点位来自同一画面，黑伞和绿色拖尾可能混入，不能把它当独立的骨架准确率。',
'长刃 W1 记录 100 个轴端样本，伞与线端 W2 记录 103 个。握点与腕点均存在的帧分别为 53 和 31 帧。F174–177 放大后发现握刃的是靠腰的手，已修订。最大腕握差从 144.22 降至 28.84 px。许多握点和腕点取自同一标记，零差值只表示内部一致。F160、168、180 的刃向跳变超过 65°，前两处部分裁切或遮挡，F179–180 可看到从竖直到横向，禁止直接跨帧匀速插值。',
'**三处需区分的接触。** F86–88 伸直脚端叠在伞附近，脚点至估计轴线约 39 px，脚至 K 头心至少 93 px。F178 K 手臂伸至下沿，F179–180 手端与底边有空隙，伞尖贴边，F181 下腿回收。F194 闪光集中在线端附近，F195 点状线仍连接锥形物。以上都不提供深度、受力和穿透的直接证据。',
'## 镜头与脚端',
old.slice(old.indexOf('F0–15 淡入'),old.indexOf('尚未重建骨架')).trim(),
'全片另用 F24 放射纹的 203 个蓝灰点做多尺度匹配。202 帧取得背景位置和缩放。用（髋点 − 纹样位置）÷ 相对尺度得到参考髋轨，世界位置未知。F173–184 估计尺度从 1.152 降至 0.919，因此固定窗口与全纹样中心的偏移会有差异。F219–225 的暗角使尺度读数不稳定，已排除。',
table(['角色','脚端','帧区间','横向跨度','纵向跨度'],Q.tests.map(x=>[x.id,x.point,x.a+'–'+x.b,x.x_span,x.y_span])),
'单位为 F24 参考像素。第一行低于一格估读精度，适合近似保持。其余行混有下落、换支撑、裁边和相机误差，不能据此认定滑步或强制锁脚。F141–142 G 与 F82 K 等大幅跳变已在质量表列出，角色颜色没有随换边互换。',
'## 音效、频谱与节奏',
'完整听辨中可分辨掠过声、短促撞击、金属响声和低频尾响。F226 转黑后音轨延续到 10.541202 s。16 kHz 单声道分析副本，以 512 点 Hann 窗、5 ms 步长测量。取频谱强度上升量前 10%，相邻至少 70 ms，得到 52 个候选。另保留首轮 41 个音量峰。按 0.30–1.00 s 周期搜索，自相关最高的三个周期约 300、350、420 ms，不能确认稳定音乐节拍、强拍或乐句。音效分组见 [音频数据](audio_features.json)。',
'![上方为频谱，下方为频谱上升量。绿色为画面，橙色为声音候选](spectrum.png)',
'正差表示声音较晚。32 个画面时点中，21 个在 ±1 帧内有频谱候选，12 个在 ±1 帧内有音量峰。两类算法各自取最近点，多个事件可能共用一个峰。频谱变化更适合定位这里的金属声起点，音量峰更容易落到持续声中。旧研究提到的 5 ms 在 F45 附近可见，无法推广为整片误差。',
table(['帧','秒','最近频谱峰','差值 ms','最近音量峰','差值 ms'],B.filter(b=>[37,45,53,60,81,86,113,120,125,130,143,162,172,179,194,226].includes(b.f)).map(b=>[b.f,b.s,b.flux_peak_s,signed(b.flux_delta_ms),b.rms_peak_s,signed(b.rms_delta_ms)])),
'## 项目骨架试算与筛选',
'从 [姿态轨](poses.json) 与 [镜头轨](camera.json) 取得三段局部数据，分别按 60、120 Hz 求值。读取工程构建的 FlashManFight.Core，调用 SparkyStudy.solve 与标准 StickRig。Y 轴翻转，A 暂映射到 Right。深度只按求解器约定生成。F86–88 的 FootA 固定在首次估读点，其余保持原样。任一关节缺测则跳过该样本，尤其是 G 在 F180 后画外的手脚。',
'原片伸腿时头径按约 72 参考像素估算，对应工程 57.2，约为 0.80。伸直腿投影约 248 参考像素，对应工程大腿 64、小腿 62，取约 0.52 试算。缩放系数仅为比较假设。误差为项目单位，骨长误差取两臂两腿八段中最大的绝对差。',
'![标准骨长映射对照](rig_comparison.png)',
table(['角色','动作','Hz','比例','有效 / 总样本','最大头偏差','最大髋偏差','最大骨长误差'],runs.map(r=>[r.actor,r.clip,r.hz,r.scale,r.valid+' / '+r.samples_total,r.peak_head,r.peak_hip,r.peak_bone.toFixed(6)])),
'0.80 映射下伸腿段的支撑脚与伸出脚距离过大，求解器移动髋部后仍有约 9.21 的骨长误差。0.52 在有效样本上满足骨长，但保持项目头径会使头部相对原片变大。**动作时序和支撑顺序可作参考，不能直接复制这组坐标作为定稿。** 缩放选择、深度符号及角色比例未写入项目。',
'## 复核记录和准入结论',
table(['检查','结果'],checks),
'原片逐帧检查与局部放大、独立音频听辨、浏览器原速与半速播放、静音、循环和跳转均已执行。对照视频按 24 fps 导出，帧起点相对原 PTS 最大差约 '+log.max_export_delta_ms+' ms。两次重建的视频和项目骨架结果哈希分别一致。尚未经人工签核，以下项目不作事实认定。',
manual.map(x=>'- '+x).join('\n'),
'21 段的保留理由及限制见 [筛选记录](review.json)。所有成果仅用于本地分析，正式资产准入独立处理。',
sources,
'## 证据文件',
'[媒体登记](asset.json) · [媒体流](streams.json) · [显示时间与帧哈希](frames.csv) · [镜头](shots.json) · [高变化窗口](windows.json) · [实体](entities.json) · [轨迹](tracks.json) · [器物](objects.json) · [事件](events.json) · [音画锚点](anchors.json)',
'[动作配方](recipe.json) · [分频率姿态样本](samples.json) · [工程 21 点结果](rig_study.json) · [几何检查](quality.json) · [生成日志](generation_log.json) · [播放检查](playback_check.json) · [交付核验](audit.json)']
dump('analysis_summary.md',body.join('\n\n')+'\n')
console.log(S.length,A.length,R.length,B.length,runs.length,body.find(x=>x.startsWith('F0–15')).length)
