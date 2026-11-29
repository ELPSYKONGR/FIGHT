# FlashManFight 改动记录

## 2026-11-29 双手源动作轮廓与光剑修正

- 修正双脚外展方向和肩臂脱离躯干；双手握位前移，剑本体保持定稿比例。
- 拖尾改为历史握点/剑尖扫掠面片，跟随手部平移；增加尺寸图、97帧实色连通检查和渲染日志错误门槛。
- 旧片复现轮廓断开，修正版97帧检查通过；构建、修改文件格式、核心契约、旧双人场景启动和4段媒体验证通过。完整工程的原有文档与格式问题未改动。详见本次动作目录开发记录。

## 2026-11-29 单人源动作按定稿适配

- **改动**：增加独立SourceMotionStudy场景，读取真实FBX采样，按RedStickman纯红实心连续轮廓与固定比例绘制；复用Lightsaber定稿画法，保留用户确认的双手共握，增加副手固定握位和接地段锁定。原单手基础动作与双人场景不变。
- **入口**：`scripts/source-motion.ps1`提供check/preview/export；设计与来源记录在`docs/motion-design/source-twohand-20261129/`。原始数据和输出只保存在scratch，不入Git。
- **验证**：构建、动作约束、实际画面、媒体与完整工程测试结果见该目录检查记录。

## 最近更改摘要

| 时间（本地） | 类型 | 摘要 | 涉及模块 | 提交 |
|---|---|---|---|---|
| 11-27 11:52 | fix | PowerShell 模块缓存写入工程盘缓存目录 | `scripts/fight.cmd` | `5210c98` |
| 11-27 11:44 | feat | 六段单人动作可逐帧评审并保存意见 | `src/core`、`src/data`、`src/desktop`、`tests`、`scripts` | `e2d679c` |
| 11-27 10:59 | feat | 还原旧片三拍，支持逐帧预览、导出及声画校验 | `src/core/Samples`、`src/desktop/samples`、`scripts`、`tests` | `9fbc18c` |
| 11-27 09:35 | feat | 接通 ECS 快照、桌面预览及录样 | `src/core`、`src/desktop`、`tests/core`、`scripts` | `5b5c29f` |
| 11-27 09:34 | build | 固定便携工具与缓存到工程盘 | `config`、`scripts`、构建配置 | `1957f27` |

## 2026-11-27 启动器模块缓存路径

- **提交**：`5210c98`。[统一入口](scripts/fight.cmd) 的 `PSModuleAnalysisCachePath` 缺少路径分隔符，导致模块分析缓存写到脚本旁。已改为在启动子进程之前指定 `.runtime/cache/ModuleAnalysisCache`。
- **验证**：通过 `doctor` 核对四个工具在工程盘；独立进程运行 `test` 后确认该缓存文件已生成。工作台写入与重开测试通过，未使用正式意见目录。

## 2026-11-27 单角色动作评审工作台

- **提交**：`e2d679c`。**文件与区块**：[MotionReviewClip.sample](src/core/Samples/MotionReviewClip.cs)、[MotionWorkbench.selectClip / seek / flush](src/desktop/workbench/MotionWorkbench.cs)、[MotionReviewStage._Draw](src/desktop/workbench/MotionReviewStage.cs)、[DuelActorDrawing.drawActor](src/desktop/samples/neon-duel/DuelActorDrawing.cs)、[MotionReviewFile.save](src/data/MotionReviewFile.cs)、[窗口回归](tests/desktop/workbench-flow.gd)。
- **改动**：原样片两条角色轨拆成六段静音单人预览，共用双人样片的角色画法。可慢放、逐帧、跳关键姿态；按源帧保存文字、按整段保存结论。正式记录与试评目录分开，备份和并发写保护由独立数据层负责。不写 ECS，不升级立项规则状态。
- **验证**：便携工具链构建 0 警告、0 错误，`test` 报 `MOTION_WORKBENCH_OK`；两次独立窗口进程验证自动保存、同帧异角色隔离、切换与重开。1280×720 和 960×550 两档 GPU 窗口均通过写入和重开。共享画法变更后，同机重新导出的 99 帧 MP4 与原版本 SHA-256 一致。命令和操作见[评审指南](docs/motion-reviews/README.md)与[类和函数架构图](docs/当前架构-类与函数.md)。

## 2026-11-27 阶段 A：《霓虹交锋》双人光剑样片

- **提交**：`9fbc18c`。**文件与区块**：[姿态轨 `DuelActorTrack.sample`](src/core/Samples/NeonDuelTake.cs)、[预览和采帧](src/desktop/samples/neon-duel/NeonDuelScene.cs)、[舞台绘制](src/desktop/samples/neon-duel/NeonDuelStage.cs)、[混音](src/desktop/samples/neon-duel/DuelSound.cs)、[导出入口](scripts/duel-film.ps1)、[几何测试](tests/core/NeonDuelTake.test.cs)、[成片校验 `Verify`](tests/media/check-duel.py)。
- **改动**：按旧片可见的 1.65 秒手工编排砸地、低刺格挡和反挥落空。窗口可暂停、逐帧与重播；离线导出与预览使用同一套姿态和混音。落空不触发命中特效，通用 ECS 与立项规则状态不变。
- **验证**：1280×720、60 FPS、99 帧的成片及 48 kHz AAC 音轨完整解码。两次接触的编码音画残差分别为 −1 ms 和约 0 ms；延后音轨 60 ms 的反例被拒绝。480 Hz 姿态采样仅在格挡停姿检出两剑相交。复验命令、关键帧号及测量口径见[样片说明](docs/样片-霓虹交锋.md)。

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
