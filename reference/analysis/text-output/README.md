# 文字参考学习记录

[原文目录](../../text-description/) · [共同学习记录](../learn.md) · [审美宪章](../审美宪章.md) · [剧本与交互](../剧本与交互.md)

这里保存每份文字参考的拆解和改写。原文留在原目录。按首次收录顺序分配 `TXT-0001` 这样的编号，每份材料对应一份 `TXT-编号_短标题.md`。同一材料修订时沿用编号，记下版本和理解变化。目录说明和占位文件不计为样本。

## 索引

[文字分析索引.xlsx](文字分析索引.xlsx) · [首轮结论与原创练习《守线》](守线-接触与落空.md) · [四库交手研究与实验](四库交手研究.md) · [逐文件解析](逐文件解析.tsv)

四库固定版本已逐文件解析，主库共 14,163 个文件，另列子模块 415 个。共精读 28 份，原创练习均待试拍。文件号用于检索全库，TXT 编号只用于精读笔记。

### 首轮精读

2026-12-18 从四个项目选读八份原文件，按文件分配编号。同仓库材料可能相互依赖。两份检索文本、同一来源的摘句和翻译不另计样本。下面的文件名指向本机快照，行号指向上游固定提交。八篇均已核对原文，原创练习待试拍，未收集观众反馈。

| 笔记 | 原文与固定版本 | 学习问题 | 本次工作 |
|---|---|---|---|
| [TXT-0001](./TXT-0001_偏了几寸与主动闪避.md) | [dodge.c](../../text-description/github/mud/kungfu/skill/dodge.c) · [6–14 行](https://github.com/oiuv/mud/blob/26649c7834168a4b2cf0380ec773430fd47d49aa/kungfu/skill/dodge.c#L6-L14) | 偏了几寸与主动闪避 | 删词后原因不明 |
| [TXT-0002](./TXT-0002_侧身之后是闪还是挡.md) | [parry.c](../../text-description/github/mud/kungfu/skill/parry.c) · [5–21 行](https://github.com/oiuv/mud/blob/26649c7834168a4b2cf0380ec773430fd47d49aa/kungfu/skill/parry.c#L5-L21) | 侧身之后是闪还是挡 | 对照同一起势 |
| [TXT-0003](./TXT-0003_从沉膝到剑尖上行.md) | [taiji-jian.c](../../text-description/github/mud/kungfu/skill/taiji-jian.c) · [8–43 行](https://github.com/oiuv/mud/blob/26649c7834168a4b2cf0380ec773430fd47d49aa/kungfu/skill/taiji-jian.c#L8-L43) | 从沉膝到剑尖上行 | 分开身体与剑路 |
| [TXT-0004](./TXT-0004_双栏文字能否证明落空.md) | [LuotuoFighter.txt](../../text-description/github/Luotuo-Fighter/demo_code/LuotuoFighter.txt) · [1–11 行](https://github.com/LC1332/Luotuo-Fighter/blob/908febaccc872ad800d0358f200389ed83a393fb/demo_code/LuotuoFighter.txt#L1-L11) | 双栏文字能否证明落空 | 86 对逐条复核 |
| [TXT-0005](./TXT-0005_什么时候开始受力.md) | [seedance-action-design-library.md](../../text-description/github/ai-film-general-skill/references/seedance-action-design-library.md) · [122–149 行](https://github.com/AAAAAAAJ/ai-film-general-skill/blob/efedff4cf16f8bef8476945c2e3c95d48779cc26/references/seedance-action-design-library.md#L122-L149) | 什么时候开始受力 | 区分准备与承压 |
| [TXT-0006](./TXT-0006_交手后谁还能先动.md) | [fight-system.md](../../text-description/github/skill-movie/action-choreography-reference/references/fight-system.md) · [95–165 行](https://github.com/snowfrost/skill-movie/blob/69f6db670ecf305e84f199e418bddbf2c1d988fe/action-choreography-reference/references/fight-system.md#L95-L165) | 交手后谁还能先动 | 衔接动作与手的占用 |
| [TXT-0007](./TXT-0007_撤步与滑步的分界.md) | [seedance-cases-action-vfx.md](../../text-description/github/ai-film-general-skill/references/seedance-cases-action-vfx.md) · [13–51 行，选读](https://github.com/AAAAAAAJ/ai-film-general-skill/blob/efedff4cf16f8bef8476945c2e3c95d48779cc26/references/seedance-cases-action-vfx.md#L13-L51) | 撤步与滑步的分界 | 拆开两次退移 |
| [TXT-0008](./TXT-0008_虚招落在谁身上.md) | [chan.c](../../text-description/github/mud/kungfu/skill/taiji-jian/chan.c) · [40–53 行](https://github.com/oiuv/mud/blob/26649c7834168a4b2cf0380ec773430fd47d49aa/kungfu/skill/taiji-jian/chan.c#L40-L53) | 虚招落在谁身上 | 核对程序两种后果 |

### 全库解析后增补的精读

| 笔记 | 文件号、本地原文与上游位置 | 学习问题 | 可复核的判断 |
|---|---|---|---|
| [TXT-0009](TXT-0009_先判事件再选说法.md) | [M00033 · combatd.c](../../text-description/github/mud/adm/daemons/combatd.c) · [L548–623](https://github.com/oiuv/mud/blob/26649c7834168a4b2cf0380ec773430fd47d49aa/adm/daemons/combatd.c#L548-L623) | 先判事件再选说法 | 事件分支先于文本，不能倒推距离。 |
| [TXT-0010](TXT-0010_绕后还是回到原地.md) | [M10097 · bagua-bu.c](../../text-description/github/mud/kungfu/skill/bagua-bu.c) · [L4–15](https://github.com/oiuv/mud/blob/26649c7834168a4b2cf0380ec773430fd47d49aa/kungfu/skill/bagua-bu.c#L4-L15) | 绕后还是回到原地 | 把预判放在旁观者身上，终点另查。 |
| [TXT-0011](TXT-0011_招架也能向前.md) | [M10297 · dugu-jiujian.c](../../text-description/github/mud/kungfu/skill/dugu-jiujian.c) · [L6–14](https://github.com/oiuv/mud/blob/26649c7834168a4b2cf0380ec773430fd47d49aa/kungfu/skill/dugu-jiujian.c#L6-L14) | 招架也能向前 | 防守者前进不一定已接触。 |
| [TXT-0012](TXT-0012_同是缠字谁被拖住.md) | [M10248 · chan.c](../../text-description/github/mud/kungfu/skill/dagou-bang/chan.c) · [L45–58](https://github.com/oiuv/mud/blob/26649c7834168a4b2cf0380ec773430fd47d49aa/kungfu/skill/dagou-bang/chan.c#L45-L58) | 同是缠字谁被拖住 | 同名招式的限制可能落在脚或手上。 |
| [TXT-0013](TXT-0013_重锤落下以后.md) | [M10415 · zhen.lpc](../../text-description/github/mud/kungfu/skill/hanshan-chuifa/zhen.lpc) · [L41–60](https://github.com/oiuv/mud/blob/26649c7834168a4b2cf0380ec773430fd47d49aa/kungfu/skill/hanshan-chuifa/zhen.lpc#L41-L60) | 重锤落下以后 | 目标没动也要交代发起者收势。 |
| [TXT-0014](TXT-0014_注释里的五招.md) | [M11085 · sun-finger.c](../../text-description/github/mud/kungfu/skill/sun-finger.c) · [L145–185](https://github.com/oiuv/mud/blob/26649c7834168a4b2cf0380ec773430fd47d49aa/kungfu/skill/sun-finger.c#L145-L185) | 注释里的五招 | 注释可供写作，不能证明运行行为。 |
| [TXT-0015](TXT-0015_提鞭以后看哪里.md) | [M10672 · liuhe-bian.c](../../text-description/github/mud/kungfu/skill/liuhe-bian.c) · [L4–23](https://github.com/oiuv/mud/blob/26649c7834168a4b2cf0380ec773430fd47d49aa/kungfu/skill/liuhe-bian.c#L4-L23) | 提鞭以后看哪里 | 手回收不等于自由端已回收。 |
| [TXT-0016](TXT-0016_棍梢画圆要留多大空地.md) | [M10557 · jinyuan-gun.c](../../text-description/github/mud/kungfu/skill/jinyuan-gun.c) · [L5–23](https://github.com/oiuv/mud/blob/26649c7834168a4b2cf0380ec773430fd47d49aa/kungfu/skill/jinyuan-gun.c#L5-L23) | 棍梢画圆要留多大空地 | 人能过去，长杆两端未必能过去。 |
| [TXT-0017](TXT-0017_删形容词还是删落点.md) | [F00021 · prompt-granularity-contract.md](../../text-description/github/ai-film-general-skill/references/prompt-granularity-contract.md) · [L20–33](https://github.com/AAAAAAAJ/ai-film-general-skill/blob/efedff4cf16f8bef8476945c2e3c95d48779cc26/references/prompt-granularity-contract.md#L20-L33) | 删形容词还是删落点 | 先保留能排除另一种结局的词。 |
| [TXT-0018](TXT-0018_镜头找到人时动作已经开始.md) | [F00030 · seedance-cases-crowd-staging.md](../../text-description/github/ai-film-general-skill/references/seedance-cases-crowd-staging.md) · [L32–38](https://github.com/AAAAAAAJ/ai-film-general-skill/blob/efedff4cf16f8bef8476945c2e3c95d48779cc26/references/seedance-cases-crowd-staging.md#L32-L38) | 镜头找到人时动作已经开始 | 把角色起动时刻与首次入画分开。 |
| [TXT-0019](TXT-0019_没有五官的听者.md) | [F00033 · seedance-performance-directing.md](../../text-description/github/ai-film-general-skill/references/seedance-performance-directing.md) · [L147–164](https://github.com/AAAAAAAJ/ai-film-general-skill/blob/efedff4cf16f8bef8476945c2e3c95d48779cc26/references/seedance-performance-directing.md#L147-L164) | 没有五官的听者 | 让外物继续运动，停手才有参照。 |
| [TXT-0020](TXT-0020_第一次偏差出现在哪里.md) | [F00023 · review-iteration-post.md](../../text-description/github/ai-film-general-skill/references/review-iteration-post.md) · [L64–82](https://github.com/AAAAAAAJ/ai-film-general-skill/blob/efedff4cf16f8bef8476945c2e3c95d48779cc26/references/review-iteration-post.md#L64-L82) | 第一次偏差出现在哪里 | 固定原因以外的输入，允许后果跟着变。 |
| [TXT-0021](TXT-0021_抓住以后还能怎样动.md) | [S00010 · contact-constraint-topology.md](../../text-description/github/skill-movie/action-choreography-reference/references/contact-constraint-topology.md) · [L7–20](https://github.com/snowfrost/skill-movie/blob/69f6db670ecf305e84f199e418bddbf2c1d988fe/action-choreography-reference/references/contact-constraint-topology.md#L7-L20) | 抓住以后还能怎样动 | 握点受限仍可保留转动。 |
| [TXT-0022](TXT-0022_破绽怎样消失.md) | [S00011 · exchange-response-logic.md](../../text-description/github/skill-movie/action-choreography-reference/references/exchange-response-logic.md) · [L25–38](https://github.com/snowfrost/skill-movie/blob/69f6db670ecf305e84f199e418bddbf2c1d988fe/action-choreography-reference/references/exchange-response-logic.md#L25-L38) | 破绽怎样消失 | 把恢复写成重新可用的动作条件。 |
| [TXT-0023](TXT-0023_器物末端不总跟手同步.md) | [S00016 · weapon-body-dynamics.md](../../text-description/github/skill-movie/action-choreography-reference/references/weapon-body-dynamics.md) · [L105–150](https://github.com/snowfrost/skill-movie/blob/69f6db670ecf305e84f199e418bddbf2c1d988fe/action-choreography-reference/references/weapon-body-dynamics.md#L105-L150) | 器物末端不总跟手同步 | 握点、轴向和自由端分开控制。 |
| [TXT-0024](TXT-0024_快段里到底改变了几次.md) | [S00019 · close-exchange-density.md](../../text-description/github/skill-movie/action-rhythm-editing/references/close-exchange-density.md) · [L5–19、77–97](https://github.com/snowfrost/skill-movie/blob/69f6db670ecf305e84f199e418bddbf2c1d988fe/action-rhythm-editing/references/close-exchange-density.md#L5-L97) | 快段里到底改变了几次 | 分开记肢体重音和局面变化。 |
| [TXT-0025](TXT-0025_战报末句是谁加的.md) | [L00009 · print_DND_fighter_baichuan.ipynb 摘录](../../text-description/github/Luotuo-Fighter/demo_code/print_DND_fighter_baichuan.ipynb.cell12.txt) · [单元 12](https://github.com/LC1332/Luotuo-Fighter/blob/908febaccc872ad800d0358f200389ed83a393fb/demo_code/print_DND_fighter_baichuan.ipynb) | 战报末句是谁加的 | 存档字段和最终播报需要分开核对。 |
| [TXT-0026](TXT-0026_防护动作遇到躲避尾句.md) | [L00012 · BattleExample.pptx](../../text-description/github/Luotuo-Fighter/figures/BattleExample.pptx) · [第 1 页](https://github.com/LC1332/Luotuo-Fighter/blob/908febaccc872ad800d0358f200389ed83a393fb/figures/BattleExample.pptx) | 防护动作遇到躲避尾句 | 先问动作能否到达另一个人。 |
| [TXT-0027](TXT-0027_两条路怎样重新相遇.md) | [L00006 · edge_data_2.txt](../../text-description/github/Luotuo-Fighter/demo_code/edge_data_2.txt) · [L3–14](https://github.com/LC1332/Luotuo-Fighter/blob/908febaccc872ad800d0358f200389ed83a393fb/demo_code/edge_data_2.txt#L3-L14) | 两条路怎样重新相遇 | 两路抵达同一处，状态未必相同。 |
| [TXT-0028](TXT-0028_名字相同不能保证位置相同.md) | [L00008 · node_data_2.txt](../../text-description/github/Luotuo-Fighter/demo_code/node_data_2.txt) · [L3–12](https://github.com/LC1332/Luotuo-Fighter/blob/908febaccc872ad800d0358f200389ed83a393fb/demo_code/node_data_2.txt#L3-L12) | 名字相同不能保证位置相同 | 按编号连通，按物件与叙述再验身份。 |

### 如何用表

1. **学习索引**按 TXT 编号管理。点篇名打开同目录笔记，原文在本机快照，版本链接可回到 GitHub。进度指原创练习的复核进度。新增时在表末追加，沿用日期格式和进度下拉，首页计数覆盖第 6–505 行。正式更改同时登记本页。
2. **交手拆解**有 43 条精读记录。按事件筛选，核对原句、歧义和可见结果。**近远对照**的 B6、B7 只改初始空隙，试算规则见《守线》。
3. **双栏复核**保留 86 对的原行和行内序号。逐字比较完整字符串，显示时省略共同前缀，若只剩标点可回到[整句](../../text-description/github/招式双栏.txt)。右栏先判明写躲避、触及或仍受限制，再标含“试图”的尝试，余下归“未明示躲避”。这是本文的阅读分类，不能由标签推定命中。
4. **招式检索**按[摘排本](../../text-description/github/招式与应对.txt)行号查原句，源文件相对 [mud/kungfu/skill](../../text-description/github/mud/kungfu/skill/)。在身体词列筛选“包含 身子一侧”。原分组来自消息数组，字词是机器摘取，可能包含同形词或遗漏词。3,361 条逐行核对了位置与字符串，精读范围以上表为准。检索表与双栏表对应本次快照，修改外部文本不会自动刷新。
5. **全库范围**按仓库统计，第 14 行打开研究报告与八份明细。**文件清单**按文件号检索 14,578 条路径，点击路径可回固定版本，查看上游需要联网。各表统计口径见[明细与复核方法](四库交手研究.md#明细与复核方法)。
6. **战报实验**把原字段与通用尾句分开。按 P 编号联查双栏复核，先看 7 条重复和 5 条待解释的衔接，再核对[尾句来源](TXT-0025_战报末句是谁加的.md)。

关联视频只作对照。参看 [VID-0001 S07，F86–92](../mov-output/01_阿尔法vs伞_BV1JZ4y1G742/动作描述与提示词.md)，脚端与伞杆重叠，随后黑方退开。仅凭这段描述不能排除主动退开，也不能把它算作上述文字的配套视频。

## 每篇怎样学

1. **读出原意。** 标明来源、章节或段落，保留必要的关键措辞。先用自己的话复述发生了什么，再分别列出原文明说、可以推断、仍有歧义的内容。原文中的要求和偏好单列，保留适用范围。
2. **找出值得学的写法。** 选出真正起作用的动词、句序、停顿或信息留白。删去或替换其中一处，说明读者对动作、人物或局势的理解会怎样变化。评语类材料则记录具体问题、修改建议和判断改善的依据。
3. **落实到画面。** 把关键语句拆成起始状态、变化和结果。涉及器物时分清身体通用动作、持械共性、具体武器对身体的限制和器物自身运动。涉及剧情与心理时追踪目标、阻碍、选择、回应与后果，并重点把心理词翻译为**无台词肢体信号**（微停顿、重心犹豫、视线先动、呼吸与起手习惯）。独处、群体和环境变化都可以构成场面。
4. **尝试迁移。** 保留最有价值的关系，换一个人物目标或环境，写一段原创场面。需要生成时给出可直接试用的提示词，适合交互控制时写明触发条件、状态变化和退出条件。补写的镜头、时长、声音等标为创作选择。
5. **核对并修订。** 有对应视频时，逐项对照时间码或帧号，保留相符、冲突和无法判断之处。没有视频时写出能区分不同解读的观察点。把理解变化和待验证问题记入 [learn.md](../learn.md)，专题页只补充有出处、能复用的内容。

## 怎样把一句话变成可检验的动作

以下是自拟示例，不计入样本。假设原文写“他伸手去接，指尖却在杯沿前停住了。”

- **明说的动作**是手接近杯沿、停在接触之前。“却”让读者预期的接杯动作落空。删掉“在杯沿前”，观众就可能读成已经接住。
- **未定的原因**可能是犹豫，也可能是发现杯子太烫。先保留两种解读，别把其中一种写成人物事实。
- **原创改写**换成独自登车的人。手伸向验票口，票角停在感应区外，车门提示音响起，手收回。保留“即将完成却主动中止”的节奏。
- **验证办法**是静音回放，检查票角与感应区之间是否一直有空隙，再问观众是否看出他最终没有验票。如果观众以为刷卡失败，先改遮挡或停顿，再判断是否需要补剧情。
