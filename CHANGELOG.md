# FlashManFight 改动记录

## 最近更改摘要

| 日期 | 摘要 | 涉及模块 |
|---|---|---|
| 12-17 | 阿尔法 vs 伞全片解析，21 段、24 个单人动作、26 个关系事件，加入原画重建对照和标准骨架试算 | reference/analysis、文件索引 |
| 12-16 | 提交参考素材与分析成果，补齐独立动作工作台，视频与 FBX 由 Git LFS 管理 | reference、工作台、仓库配置 |
| 12-15 | 锁定 Flow 角色剪影与核心问题，集中归档动作试作 | 文档、场景入口、历史试作 |
| 12-15 | Flow 行走、奔跑和沉思三段 GIF 对照，提取 36 个二维姿态并用坐标重绘 | 本地视频研究 |
| 12-15 | Google Flow 双人 GIF 逐帧对照、八秒配乐试听版和三段提示词 | 本地视频研究 |
| 12-15 | FightAnim3 双人 GIF 拆为十段，核对换边、两次相对停留与被动离地状态 | 本地视频研究 |
| 12-15 | 单人动作增加释放、取消、受扰、失衡和改意图分支，按 3 同屏比较 | Solo、试验场、测试、媒体导出 |
| 12-15 | FL V YOYO F717–737 补前后文，原画、双人和两份单人轮廓可切换，解说默认折叠 | 本地视频研究 |
| 12-15 | 汇总六片动作库，生成可筛选总表和六段原画与轮廓半速 GIF | 本地视频研究 |
| 12-14 | 反向启动改为复现《武器大师》原片，并生成同屏对照 | Solo、单人试验场、媒体导出、契约测试 |
| 12-14 | 加入 Sparky 单人原片对照、两套骨骼比例和逐帧轮廓统计 | Solo、桌面试验场、脚本、测试 |
| 12-14 | 六类单人动作、转身入口匹配及 21 点三维骨架 | Solo、桌面试验场、测试 |
| 12-03 | 平铺角色与武器设计文档并纳入目录规范 | 规范、文档、索引 |
| 12-02 | 研究双人交手与导演编辑 | 文档、样片分析 |

## 2026-12-17 阿尔法 vs 伞全片解析

[视频索引](reference/analysis/output/视频分析索引.xlsx) 记录原片和结果的相对路径。[分析报告](reference/analysis/output/01_阿尔法vs伞_BV1JZ4y1G742/analysis_summary.md) 记录背景校正、持握与支撑、32 个音画时点和三组动作的 60 / 120 Hz 试算。[对照页](reference/analysis/output/01_阿尔法vs伞_BV1JZ4y1G742/review.html) 支持按关系事件定位。首轮 6 个动作已扩展至 24 个。伸腿按头径映射出现骨长偏差，保留分析结果，未进入正式资产库。

FFprobe 与 FFmpeg 核对 252 帧，Node 回读 8 张工作表。重建 MP4 与 21 点骨架结果各自复跑哈希一致。Edge 校验 21 段、26 个事件跳转及原速、半速、循环、静音和逐帧操作。`.\scripts\fight.cmd test` 返回 0，核心、桌面及两套 Flow 检查通过。构建 0 警告、0 错误，文档检查另报 4 条旧路径提示，规则检查另报 31 条引用与模板提示。

## 2026-12-15 Flow 单人基础动作

本地 `scratch/solo-motion/flow-basic/index.html` 与 motion.json。FFprobe 读取三个 GIF 各 128 帧的时间，FFmpeg 解码，Node 检查 36 组 13 点，Edge 查看原画、估计点和二维连线。M003、M004 仅标记换步选段，M010 在 16 个关键姿态间插值。未修改来源和游戏运行时。

## 2026-12-15 Flow 试片

本地 `scratch/solo-motion/flow-study/` 保存 flow-cut.mp4、score.wav、score.mjs 和 Flow下一轮提示词.md。FFprobe 核验原 GIF 共 128 帧、8 秒，FFmpeg 解码试听版并检查换位、失衡、落地与尾帧。声音为新合成，末段以 F116 保持，未修改源文件或运行时。

## 2026-12-15 FightAnim3 多视角分析

本地入口 `reference/mov_analysis/example/index.html`，同目录提供 README、姿态图、事件 JSON 和逐帧 CSV。FFprobe 核对 90 帧各 40 ms，FFmpeg 逐帧哈希确认 F74–88 完全重复，Edge 核对 90 帧、10 段、6 个姿态和回放控件。状态转换为分析建议，未改游戏逻辑。

## 2026-12-15 单人动作状态机

ActionFlow 分开记录动作结果、身体阶段与后继意图，ActionPreview 提供六条预设路径。通过 `fight.cmd branch-media` 导出 1280×720、60 FPS、568 帧的半速对照，检查分支画面。分支契约随 `fight.cmd test` 运行，覆盖释放边界、落地约束、受扰后补步、收势后改意图和六路连续采样。未接入双人碰撞判定。

## 2026-12-15 从观众视角复看同一回合

在 `scratch/solo-motion/motion-references/fl-scan/` 运行 `node story.mjs`，由 story.template.html 和本地帧图、图集生成单文件 `观众视角.html`。Edge 逐帧切换 4 组各 21 帧，核对 F732 四组画面不同。将观众对动机、受击的解读与画面证据分开，未修改游戏逻辑。

## 2026-12-15 双人同框样片

本地 `scratch/solo-motion/motion-references/duo.gif` 与 `duo.png` 保留源帧号。FFprobe 核对慢放 15 帧、3 秒，抽查六帧对照图。结合原画与已校正轨迹区分人物、手外线迹和镜头位移。原始片段 18 fps，未修改运行时。

## 2026-12-15 单人关节配合

本地入口 `scratch/solo-motion/motion-references/关节配合.html`。用 `node coordination.mjs <工程内 FFmpeg 路径>` 生成对照页和 coordination.json，核对 15 帧共 165 个二维点的裁切范围，并在 Edge 检查叠图。胸肩按汇合点估计，脚端与旧踝点分开记录。未改原库和运行时。

## 2026-12-15 六片素材汇总

本地入口 `scratch/solo-motion/motion-references/动作素材总览.html`。运行 `node overview.mjs <工程内 FFmpeg 路径>` 核对 1518 条目录记录与单段 JSON、PNG 存在性。Edge 回读 1454 条有轮廓，53 条含人工点位。FFprobe 解码慢走、跑动、换向、起落、翻身和再启动 GIF，依次 42、22、18、50、18、21 帧。未改运行时。

## 2026-12-15 虐殺の神です单片精扫

本地输出位于 `scratch/solo-motion/motion-references/god-scan/`。全片 1332 帧，97 个时间段，2259 份角色轮廓含局部遮挡。运行 `node verify-library.mjs` 检查图集还原与图层分离，Edge 加载 194 张图集并核对 192 组双向切换。FFmpeg 解码全片对照 55.5 秒及慢步分解 14 秒。运行 `node walk.mjs` 对照 F665–832 脚底跨度，单步约 21 帧。未改动游戏运行时。

## 2026-12-15 阿尔法 vs 伞单片精扫

本地结果位于 `scratch/solo-motion/motion-references/alpha-scan/`。F3–225 共 446 个角色帧，445 份轮廓含局部遮挡，F162 黄绿缺测。保留 9 份人工点位。运行 `node verify-library.mjs` 核对图集还原与分层，Edge 核验 80 张图集、78 组双向切换，FFmpeg 完整解码四栏回放 252 帧、10.5 秒。未导入运行时。

## 2026-12-15 Sparky 单片精扫

本地输出在 `scratch/solo-motion/motion-references/sparky-scan/`。用 FFprobe 核对 1830 个显示时间戳，FFmpeg 解码全片回放及 50、69 帧慢放。运行 `node verify-library.mjs` 核对 3163 份可见图层，Edge 加载 288 张图集、核验 286 组双向切换。运行 `node marks.mjs` 和 `node study.mjs` 映射 30 个项目关键姿态，独立估计背景横移。未修改游戏运行时。

## 2026-12-15 武器大师原版单片精扫

本地输出位于 `scratch/solo-motion/motion-references/wm1-scan/`。运行 `node verify-library.mjs` 核对 516 张图集和 7004 份可见图层，Edge 验证 511 组前后切换。FFmpeg 完整解码四栏回放 5114 帧。运行 `node marks.mjs` 与 `node reversal.mjs` 对照 ReversalMotion 中 11 个关键姿态，F542 与 F543 白色轮廓交并比为 97.96%。单独保存保留停顿的参考点位，未更改运行时。

## 2026-12-15 武器大师 4 单片精扫

研究结果保存在 `scratch/solo-motion/motion-references/wm4-scan/`。F104–1708 共 134 段，绿色使用群体轮廓，不拟合多人共用关节。运行 `node verify-library.mjs` 核对 2792 份轮廓及连通块面积，`node landing.mjs` 核对 7 帧人工点位。Edge 加载全部 268 张图集并验证 266 组前后切换。FFmpeg 完整解码四栏视频 2098 帧和慢放 86 帧。未改动游戏运行时。

## 2026-12-15 FL V YOYO 单片精扫

在 `scratch/solo-motion/motion-references/fl-scan/mechanics/` 补充 F414–440、F452–475、F723–747 三段共 76 帧的校正回放与轨迹。中段新增 24 帧黄绿角色局部人工点位。运行 `node measure.mjs`、`node tracks.mjs`、`node review.mjs` 核对雪地位移与支撑区间，FFmpeg 解码 76 帧。上级目录运行 `node verify-library.mjs` 复核原库 2598 份轮廓。新标注单独保存，未改动运行时。

新增近身细线、宽色块和其他异色分层，角色库可对齐前一帧，配套逐帧 CSV 和 1920×1080 四栏同步回放。原片重新导出的 2077 个 JPEG 与本地原帧逐字节一致。运行 `node verify-library.mjs` 验证子层无重叠、无遗漏，Edge 加载 172 张图集，FFprobe 核对视频 18 fps、2077 帧。

复查淡入、闪白和淡出边界后，覆盖 F171–192、F194–1470，两人合计 2598 份可见轮廓，含局部遮挡。新增分段提示、平移对齐与短程肢体编号。运行 `node measure.mjs`、`node verify-library.mjs` 核对人工样本关联与图集还原。Edge 核验区间跳转和 168 组双向切换。以下为此前各阶段记录。

补充中轴折线、推测点和同角色原片连播。运行 `node measure.mjs`、`node library.mjs`、`node verify-library.mjs`，确认 2576 份中轴和 1116 份躯干与腿部候选。Edge 验证 168 组前后切换。人工样本的误差和局限见本地素材库说明。

本地角色库在同目录的 `library/index.html`。按 86 个时段拆出 172 个角色片段。运行 `node library.mjs` 和 `node verify-library.mjs`，图集回读与 2576 份人物轮廓、2263 份异色层逐像素一致。16 个角色画格保留缺失。Edge 核对图集加载、逐帧循环、帧号检索和同帧换人。

追加 F414–440 换步和 F723–747 双人衔接的分色连线、整段循环及四分之一速并排对照。重新运行 `node marks.mjs` 和 `node build.mjs`，累计 52 帧、77 份角色姿态、818 个点。FFprobe 验证慢放视频为 416 帧。

本地输出位于 `scratch/solo-motion/motion-references/fl-scan/`，不随仓库分发。运行 `node build.mjs` 核对 2077 帧索引、89 段覆盖、481 个关节点归属及身体与异色像素互斥。FFprobe 核对并排视频为 18 fps、2077 帧。人工点位覆盖 33 个不同画格。游戏入口和运行时数据未变。

## 2026-12-14 反向启动原片复现

- `reversal` 改用《武器大师》原版 F530～543 的 11 个关键姿态，复用 Sparky 插值、骨长约束和落脚锚点。单人播放到末帧暂停。
- `.\scripts\fight.cmd test` 和 `.\scripts\fight.cmd reversal-media` 通过。133 个四分之一帧样本内支撑脚最大滑移为 0.00000。原速和半速共 102 帧。同屏四分之一速视频通过解码，136 帧。C# 构建 0 警告、0 错误，规则包有 31 条既有提示。

## 2026-12-14 前移、急停与反向启动试作

- 在单人试验场加入 `reversal` 与 `reversal-media`。试作沿用定稿骨骼比例，通过根位速度、双脚落点、足尖朝向和肩髋时序控制前移和反向启动。参考原片用于观察姿态和节拍。
- `.\scripts\fight.cmd test` 通过。577 个采样姿态内，支撑脚底和脚尖最大位移均为 0.00000，关节峰值位移为每四分之一帧 4.07 场景单位。C# 构建 0 警告、0 错误。规则包另有 31 条既有提示。
- `.\scripts\fight.cmd reversal-media` 通过。导出原速和半速共 435 帧，1280×720，60 FPS。`.\scripts\fight.cmd solo-media` 回归通过，原有两条路线共 1126 帧。

## 2026-12-14 Sparky 单人原片对照

- 新增 `sparky` 与 `sparky-media`，取本地片源 F1236～1285 的 30 个手工姿态，分离镜头横移，约束支撑脚并在离地时放开踝部深度。原有六类路线保持独立。
- `.\scripts\fight.cmd sparky-media` 通过。1600×800、48 FPS、500 帧。两种比例各对比原速 50 帧，蓝红轮廓平均交并比分别为 77.09%（估算比例）和 66.75%（项目比例）。结果只衡量当前片段的轮廓重合度。
- `.\scripts\fight.cmd test` 通过。两套比例各取 197 个样本，连续支撑脚底最大位移 0.0000，四肢骨长、支撑时序和关节位移检查通过。C# 构建 0 警告、0 错误。规则包校验另有 31 条既有提示。

## 2026-12-14 单人基础运动

- 增加 [Solo](src/core/Solo/README.md) 与[试验场](src/desktop/samples/solo-motion/README.md)，移动、下沉、起跳、落地、转身和恢复共用一套动作。转身从三个入口择优。
- `scripts\fight.cmd test` 通过两条路线的 4504 次四分之一帧检查，支撑脚最大滑移为 0，腿部最小余量 7.20。核心、格式、桌面探针通过，编译 0 警告 0 错误，立项规则包仍报告 31 条跨表引用与待补模板告警。
- `scripts\fight.cmd solo-media` 经 GPU 采帧及 FFmpeg 编码，核对 1280×720、60 FPS、1126 帧。看过六姿态图与转身、腾空取样帧。

## 2026-12-03 角色与武器设计目录平铺

- 设计文档按角色名或武器名命名，配图与文档同级。同步更新索引、文档入口及相对链接。
- 将平铺、命名与清单维护要求写入项目规范，由 docs 目录说明集中管理角色与武器设计文件。 核对 10 个设计文件和规则链接，确认两处目录均为平铺。再次运行测试，构建及探针通过，规则告警仍为 31 条。
- 核对设计文档的 11 条相对链接及两张配图的 SHA-256。运行 `.\scripts\fight.cmd test`，退出码 0，构建 0 警告 0 错误，规则包仍有基线中的 31 条告警。

## 2026-12-02 动作编排与导演工作台研究

- [研究报告](docs/FlashManFight-动作编排与导演工作台研究报告.md)对照主参考、已有试作、六部扩展参考和当前代码，提出双人接触、人工锁定及导出修订的分阶段核验方案。原始取样与三时点对照图保存在本地 scratch。
- 核对报告内 28 个不同的本地链接目标，均可访问。运行 `.\scripts\fight.cmd test` 退出码 0，核心与桌面探针通过，构建 0 警告、0 错误。规则包另有 31 条引用与待补模板告警。

## 2026-12-01 工程文档梳理

- [文件索引](FILE_INDEX.md)与[架构总览](docs/ARCHITECTURE.md)接入核心、数据、桌面场景、工具、测试与立项分说明。首页补上本地工作台、搬迁依赖和两个场景入口。
- [工程经验](LESSONS.md)记录已有 ADR 与搬迁问题，增加[协作提交模板](.github/pull_request_template.md)。旧模块退役经过保留在 11 月 30 日条目。
- 验证通过。61 份工程 Markdown 中核对了 345 个本地文件或目录链接，缺失 0 个。运行 `.\scripts\fight.cmd test` 返回 0，34 份立项文档检查通过，C# 构建 0 警告、0 错误，核心与桌面探针通过。规则包仍输出 31 条跨主题引用及待补模板告警。

## 2026-12-01 首批 FBX 动作整理与工作台查看器

- 在本地 `reference/fbx-library/` 整理 6 个优先动作包、3 个 CMU 剑术参考和 1 个配套模型，核对副本 SHA-256。文件索引覆盖 2,683 个 FBX，实际导入抽查 125 个。
- `scratch/motion3d-workbench/` 的右栏新增 FBX 查看器，可选片、暂停、拖进度、旋转、平移、缩放和显示骨架。默认定位本地素材库。
- 专项验证通过 KayKit 22 片段包、Quaternius 43 片段包、CMU 纯骨架以及静态模型。Godot 直接打开静态 KayKit 模型时记录一次外贴图资源查找错误，预览继续运行。`fight.cmd test` 退出码 0，构建 0 警告 0 错误，规则校验仍有 31 条引用和待补模板告警。

## 2026-12-01 原 FBX 3D 转 2D 同屏对比、重剑武器设计定稿与武器类型自动分析

- **重剑设计定稿与冷兵器绘制**：新增 [docs/weapon-design/Greatsword.md](docs/weapon-design/Greatsword.md)（锚定 `Human_Greatsword.fbx` 实测比例：全长 `4.54D`、护手宽 `0.78D`、宽刃明暗双金属面、严格零武器特效）及 [src/desktop/drawing/GreatswordDrawing.cs](src/desktop/drawing/GreatswordDrawing.cs)。
- **FBX 转换时自动武器类型分析（`src/core/Motion3D/`，零 Godot 依赖）**：新增 `Motion3DClip`、`Motion3DRetarget` 与 `Motion3DWeaponAnalyzer`，结合 3D 骨骼运动学（双手共握率、平均握距、握持拓扑）与 FBX 资产路径/模型线索自动判定武器类型（`Greatsword` / `Polearm` / `OneHandSword` / `Lightsaber` 等）及是否启用武器特效。
- **原生 FBX 左右同屏对比（`src/desktop/samples/motion3d-demo/`）**：通过 Godot 4.6 原生 `FbxDocument` 运行时直接加载 `HumanM_Model.fbx`、`Human_Greatsword.fbx`、`HumanM@Attack2H01.fbx` 与 `HumanM@CombatIdle2H01.fbx`，实现左原 FBX 3D 模型 vs 右 2D 火柴人无特效重剑 1280×540 60 FPS 同屏逐帧同步对比。
- **验证**：`tests/core/Motion3DTests.cs` 挂入 `CORE_SMOKE_OK`（`MOTION3D_CONTRACT_OK`）；`motion3d-demo.ps1 export` 与 `.\scripts\fight.cmd test` 全部 0 警告 0 错误通过。

## 2026-11-30 样片中段 1:1 高张力视觉复刻与跨音乐积木重编排

- **核心层（`src/core/Duel/`，零 Godot 依赖）**：围绕《光剑决斗》`0:08.95–0:15.40` 52 帧逐拍视觉真值升级 `SaberDuelLibrary`、`DuelExchangeBlock`、`MusicCueSheet` 与 `DuelChoreographer`：精准还原低俯滑铲飞劈同对角线贴合锁剑、猫步蓄力疾冲大扇挥空与贴地潜避、潜蹲暴起满月三连重斩、近身竖扇封挡与上下快拼、头顶天幕圆弧斩与平扫潜避、以及超深大弓步单手水平直刺贴胸竖挡定格与左手平伸亮掌武术宗师收势，并内置起落步防微滑钳制；`Song B` 无需改动任何关键帧即可复用同一套高张力积木自动重排并通过 `DuelVerifier` 四分之一帧物理与因果校验。
- **表现与混音层（`src/desktop/`）**：`ReferenceSaberDrawing` 新增基于高密子帧轨迹的 `drawReferenceSaberSmear` 实心纯白霓虹大扇面残影渲染（免疫大角度自交）；`DuelChoreoScene` 升级原片同比例舞台构图、深海径向夜蓝背景、大范围冰蓝柔光晕与水平宽银幕变形眩光（Anamorphic Lens Flare），并由 `scratch/duel-choreo-20261130/duel-choreo.ps1` 导出 `song_a.mp4`、`song_b.mp4`、52 帧对比网格及左原片右复刻同屏同步视频 `song_a_side_by_side.mp4`。
- **验证**：`tests/core/DuelChoreographerTests.cs` 挂入 `CORE_SMOKE_OK`；`.\scripts\fight.cmd test` 与 `duel-choreo.ps1 export` 全部 0 警告 0 错误通过（`DUEL_CHOREO_CORE_OK`、`DUEL_CHOREO_OK`、`DUEL_MEDIA_OK`、`DUEL_COMPARE_OK`）。

## 2026-11-30 核心框架清理

- 按主持人锁定清单删除旧双人样片、旧单手与 FBX 试作、绑定旧样片的动作工作台及相关测试、脚本；清除已退役入口。
- `ReferenceSaberDrawing.cs` 迁入 `src/desktop/drawing/`，SHA-256 与迁移前一致；保持命名空间兼容两套 saber-flow。保留 ECS、空数据项目、三标记探针、便携工具链、角色与武器定稿、全部立项规则与新试作。
- 同步 README、文件索引、当前架构、光剑源码链接和 AGENTS 的退役模块条目；历史记录保留文字溯源，移除指向退役文件的链接。
- 验证：`fight.cmd test` 已通过 ECS、文档、规则结构、构建、格式及桌面探针，构建 0 警告 0 错误、退出码 0；规则校验仍有 31 条既有引用告警，Godot 输出系统证书库读取错误，严格零告警零错误验收尚未满足。保留原规则包，不通过修改语义或过滤日志消除告警。
- 专项核对：两套场景现有 `check` 分别返回 `FLOW_CHECK_OK`（2,089 次取样）与 `FLOW_V2_CHECK_OK`（1,777 次取样）；保留资产 SHA-256 核对通过（光剑 README 仅更新源码链接），更新文档的本地链接全部有效。


## 2026-11-30 多 AI 协作规范与基线门禁修复

- **防爆仓与基线修复**：在 [.gitignore](.gitignore) 中忽略 `/reference/` 与 `/reference_重复文件清单.txt`；修正[核验备忘](立项/评审备忘_动作组合与音乐驱动_20261128.md)第 1、3 行的禁用词；通过便携 `.NET SDK` 格式化 `BasicMotion.cs`、`BasicMotion.Poses.cs` 与 `BasicMotion.Check.cs` 消除全工程空白格式阻断。
- **协作与文档同步**：新增根目录 [AGENTS.md](AGENTS.md) 明确多 AI 协作红线、目录归属、分支策略与提交前门禁；同步更新 [FILE_INDEX.md](FILE_INDEX.md) 与 [docs/当前架构-类与函数.md](docs/当前架构-类与函数.md)，补齐单手基础动作与双手源动作入口。
- **验证**：全工程 `.\scripts\fight.cmd test` 与 `.\scripts\basic-motion.ps1 check` 全部通过，0 警告 0 错误。

## 2026-11-29 残影柔化与双脚同向

- 按用户最新反馈，双脚统一沿人物前向，保留解剖身份和接地锁定。
- 历史握点与角度用连续插值生成弧面，取消残影内部线框；白色面片沿时间和刃向渐隐，红光边缘柔和衰减，亮刃及角色动作不变。
- 构建0警告0错误、修改文件格式检查、核心契约、旧双人场景启动、97帧实色连通检查和4段视频验证通过；已查看实际挥击/收势帧。全工程原有文档和格式阻断同前，未改动。

## 2026-11-29 双手源动作轮廓与光剑修正

- 修正双脚外展方向和肩臂脱离躯干；双手握位前移，剑本体保持定稿比例。
- 拖尾改为历史握点/剑尖扫掠面片，跟随手部平移；增加尺寸图、97帧实色连通检查和渲染日志错误门槛。
- 旧片复现轮廓断开，修正版97帧检查通过；构建、修改文件格式、核心契约、旧双人场景启动和4段媒体验证通过。完整工程的原有文档与格式问题未改动。详见本次动作目录开发记录。

## 2026-11-29 单人源动作按定稿适配

- **改动**：增加独立SourceMotionStudy场景，读取真实FBX采样，按RedStickman纯红实心连续轮廓与固定比例绘制；复用Lightsaber定稿画法，保留用户确认的双手共握，增加副手固定握位和接地段锁定。原单手基础动作与双人场景不变。
- **入口**：`scripts/source-motion.ps1`提供check/preview/export；设计与来源记录在`docs/motion-design/source-twohand-20261129/`。原始数据和输出只保存在scratch，不入Git。
- **验证**：构建、动作约束、实际画面、媒体与完整工程测试结果见该目录检查记录。

## 2026-11-27 启动器模块缓存路径

- **提交**：`5210c98`。[统一入口](scripts/fight.cmd) 的 `PSModuleAnalysisCachePath` 缺少路径分隔符，导致模块分析缓存写到脚本旁。已改为在启动子进程之前指定 `.runtime/cache/ModuleAnalysisCache`。
- **验证**：通过 `doctor` 核对四个工具在工程盘；独立进程运行 `test` 后确认该缓存文件已生成。工作台写入与重开测试通过，未使用正式意见目录。

## 2026-11-27 单角色动作评审工作台

- **提交**：`e2d679c`。**文件与区块**：MotionReviewClip.sample、MotionWorkbench.selectClip / seek / flush、MotionReviewStage._Draw、DuelActorDrawing.drawActor、MotionReviewFile.save、窗口回归。
- **改动**：原样片两条角色轨拆成六段静音单人预览，共用双人样片的角色画法。可慢放、逐帧、跳关键姿态；按源帧保存文字、按整段保存结论。正式记录与试评目录分开，备份和并发写保护由独立数据层负责。不写 ECS，不升级立项规则状态。
- **验证**：便携工具链构建 0 警告、0 错误，`test` 报 `MOTION_WORKBENCH_OK`；两次独立窗口进程验证自动保存、同帧异角色隔离、切换与重开。1280×720 和 960×550 两档 GPU 窗口均通过写入和重开。共享画法变更后，同机重新导出的 99 帧 MP4 与原版本 SHA-256 一致。命令和操作见评审指南与[类和函数架构图](docs/当前架构-类与函数.md)。

## 2026-11-27 阶段 A：《霓虹交锋》双人光剑样片

- **提交**：`9fbc18c`。**文件与区块**：姿态轨 `DuelActorTrack.sample`、预览和采帧、舞台绘制、混音、导出入口、几何测试、成片校验 `Verify`。
- **改动**：按旧片可见的 1.65 秒手工编排砸地、低刺格挡和反挥落空。窗口可暂停、逐帧与重播；离线导出与预览使用同一套姿态和混音。落空不触发命中特效，通用 ECS 与立项规则状态不变。
- **验证**：1280×720、60 FPS、99 帧的成片及 48 kHz AAC 音轨完整解码。两次接触的编码音画残差分别为 −1 ms 和约 0 ms；延后音轨 60 ms 的反例被拒绝。480 Hz 姿态采样仅在格挡停姿检出两剑相交。复验命令、关键帧号及测量口径见样片说明。

## 2026-11-27 阶段 A：桌面与 ECS 技术探针

- **提交**：`5b5c29f`。**文件与区块**：[ECS 类型](src/core/ECS)、[宿主主场景](src/desktop/ProbeScene.cs)、[只读视图](src/desktop/StageView.cs)、[核心测试](tests/core/ECSWorld.test.cs)、[测试分派](scripts/dev.ps1)、[媒体检查](scripts/media-probe.ps1)、[命名配置](.editorconfig)。
- **改动**：`ECSWorld.addEntity` / `setPosition` 管写入，`StageSnapshotSystem.capture` 生成与世界隔离的快照。Godot 展示三个标记，录制调用同一场景；没有实现或升级任何业务规则。
- **验证**：11 项核心契约及 C# 格式检查通过，Debug 构建 0 警告、0 错误。无头宿主打印三个标记 ID；测试脚本确认 ID 及用户目录后报告 `DESKTOP_SMOKE_OK`。反例 `WrongMethod` 触发 IDE1006。GPU 样片为 480×270、12 FPS、1 秒，H.264 与 AAC 双流完整解码，首帧三个标记均可检出。两项立项检查仍为 4 条路径告警、31 条规则引用告警。完整证据与未测项见 [ADR-001](docs/ADR-001-技术栈与ECS边界.md)。

## 2026-11-27 工程盘便携工具链

- **提交**：`1957f27`。**文件与区块**：[工具锁](config/toolchain-lock.json)、[安装与校验](scripts/setup.ps1)、[路径及环境](scripts/environment.ps1)、[本地 NuGet 源](NuGet.Config)、[SDK 版本](global.json)。
- **改动**：在工程目录下载并校验五个归档；SDK、编辑器、媒体工具、校验解释器与依赖缓存就地使用，不需要全局安装。`AssertProjectPath` 在写入前检查目标盘和路径。
- **验证**：再次执行安装时，五个归档都通过摘要校验并复用；C 盘目标被拒绝。本机还原源、四项 NuGet 缓存、Godot 编辑器数据与项目 `user://` 均位于工程盘。

## 2026-11-26 V0.1 首次版本提交

- 当前项目提交版本暂定 V0.1，完整工作台的 V1.0 目标与规则包版本分别保留。
- 新增仓库 README、VERSION 和 Git 忽略规则，提交立项材料、主题规则、结构化规则包及设计期检查工具。
- 远端地址为 https://github.com/ELPSYKONGR/FIGHT.git，初始分支为 codex/initial-v0.1，版本标签为 v0.1。
- scratch 临时脚本、备份及工具依赖保存在本机，按 Git 忽略规则管理。

## 2026-11-26 YOMI Hustle游戏参考

- 根据主持人指示，将YOMI列为E阶段重点参考，核对开发者开放测试版教程与商店页。
- 补暂停选招、预测、行动先后和回放的候选对应，修正“每拍部署”的简化描述。
- 明确音乐锚点与动作决策点、作者与对战玩家权限需要分别设计；玩法和内部架构保留待审定/待证状态。
- 修改前文件保存于scratch/立项评审-20261125/YOMI参考。


## 2026-11-26 扩展离线输出需求

- 根据U12新增浏览器横版16:9、手机竖版9:16、1080p/4K UHD及60/120 FPS八档目标，包含4K/120。
- 浏览器按成片播放场景理解，120Hz显示刷新率与120 FPS视频帧率分别定义。
- 同步R10、镜头、需求汇编和验收设计，新增冻结任务字段、独立高帧率采样、逐终端兼容性与逐预设资源测量。
- 60 FPS沿用首切片基线，八档完整能力按阶段逐一验证；当前继续设计，全部档位未测试。
- 修改前文件保存在scratch/立项评审-20261125/出片规格扩展。


## 2026-11-26 游戏概念验证阶段安排

- 根据主持人决定，将游戏概念验证归入 E 扩展阶段，并同步立项书与索引。
- 移除游戏形态须在 B 阶段前决定的要求；A–D 按桌面短视频创作主线验收。
- 游戏平台、玩法、输入适配及试玩参数在 E 阶段重新审定，方案保留为储备材料。
- 修改前文件保存在 scratch/立项评审-20261125/游戏阶段调整。


## 2026-11-26 下午 · 矛盾消解与文档清理

- 同步 `需求与规则汇编.md` §4 零接触校验状态，消除与 `30_验收矩阵.md` 的相反陈述；补充 §7 文档路径约定。
- 将 `30_验收矩阵.md` §6、§7 的 4 项新增检查并入 §1 主表（统一 19 项），原节改为说明与链接。
- 补齐 `10_决策流水线.md` §5 评审集中的 `B13`（12 条规则 + INT-01）；在 §4 补充 `exact` 与 `within_tolerance` 时间锁定与验收容差优先关系。
- 清理 `AIrules/README.md` 冗余历史快照（2026-11-25 校验记录 `OK: 12 rules, 15 checks, 2 templates` 与 1.1.1-draft 快照已归档至此），并明确“Schema 为语义事实源，脚本只覆盖结构子集”。
- 修复 `rules/动作资产库与动作切换.md:3` 的 `../RULEBOOK.md` 残留断链；补充 `12_首轮纸面用例.md` P04 种子 7 占位说明；为 `项目立项书.md` 与 `资料与研究索引.md` 的外部绝对路径补充 `[本机]` 前缀。
- 删除已过时的前两轮评审意见文件（`立项评审意见_2026-11-25.md`、`立项评审意见_第2轮_改造复核.md`）。

## 2026-11-26 立项规则与纸面契约修订

- 规则包1.1.2-draft，新增B13与QA-CONTACT-01/QA-AV-01，共15条规则、19个检查项。
- G09补正文与反例后为structured，K11/S11保留draft；当前13条structured、2条draft，全部planned。
- 固定双人纸面夹具的时间、几何、窗口、锁定与资产；输入和预期分节，含过早相遇反例与可通过变体。
- 换皮明确兼容几何复用与几何变化重新求解，来源结论按公开依据、推论和待测条件记录。
- 定义锚点误差、混音瞬态误差与编码残差，澄清历史评审的误差抵消判断。
- 交互Schema收紧重复role与none接触类型，手写校验器语义缺口登记后续任务；产品及校验器实现保持原文件。
- 本轮只进行立项设计与文档/契约核查，E2/E3评审或样片证据均待完成。
- 核查结果为15条规则、19个检查项、2个模板，退出码0、31条引用告警；18个修改文件导航及纸面算式检查通过，零接触结构探针通过。
- 修改前文件及核查记录位于scratch/立项评审-20261125/20261126。

## 2026-11-25 继续规则与立项设计

- 当前阶段为 A，技术验证、工具修正、样片和工作台实现安排在后续阶段。
- 新增音乐契约、决策流水线、状态职责及四道纸面用例，均为待评审草案。
- 规则包更新为 1.1.1-draft，新增 M12、D08 与两个检查项，共 14 条规则、17 个检查项。
- 新工程实现状态统一 planned，成熟度保留 structured；已有规则元数据 patch 递增。
- 无解时可执行候选可为空，提案记录前置条件及锁定变化；补充零接触结果语义。
- 双人单手光剑为首切片，K11 三人构图归入 E；交互 Schema 只补字段说明，结构版本沿用 2。
- 产品程序及校验器未修改；原文备份位于 scratch/立项评审-20261125/before-design-round。

## 2026-11-25 上轮文档评估

- 对照 Gemini 建议补充音乐 JSON 输入边界、导演前瞻试算/仿真前向执行与候选回退职责。
- 增加首个技术验证的产物和检查项；首样片保留 16–24 秒建议目标，排期待资源盘点。
- 统一首切片双人单手光剑与四道纸面题的实施顺序，多人/多武器按扩展需求评审。
- 核对实际 12 条注册规则，记录零接触校验冲突与尚未完成的行为验收。
- 修复搬迁后的主题规则及历史资料链接，补本目录文件索引。现有规则 ID、数值、成熟度和工程标准沿用原文。
- 原文备份及验证记录位于 scratch/立项评审-20261125；该目录未初始化 Git，当前修订以文件与备份留存。
