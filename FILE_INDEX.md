# FlashManFight 文件索引

立项基线 V0.1。仓库入口见 [README](README.md)，版本标识见 [VERSION](VERSION)。

更新日期：2026-11-27。阶段 A：已有 ECS 探针、可导出的双人手工编排样片和单角色动作评审工作台；没有实现战斗规则。类与函数调用关系见[当前架构图](docs/当前架构-类与函数.md)。

## 本次单人双手源动作

[设计适配与运行入口](docs/motion-design/source-twohand-20261129/README.md)：`SourceMotionStudy.cs`与同名场景负责真实源动作的RedStickman/Lightsaber双手适配，`scripts/source-motion.ps1`负责检查、预览、采帧和分段导出；复用`ReferenceSaberDrawing`，不更改旧单手与双人样片。

单人轮廓回归：`tests/media/check-source-silhouette.py`检查实际97帧红色连通区域；`source-motion.ps1 export`自动执行，并输出尺寸对照图及渲染错误日志。

源动作光剑残影由`ReferenceSaberDrawing.drawReferenceSaberTrail`按历史握点/角度连续插值，顶点颜色实现时间及刃向渐隐；双脚按最新反馈统一前向。最新输出与核验见[单人适配记录](docs/motion-design/source-twohand-20261129/README.md)。

## 工程入口

| 文件 | 作用与关键区块 |
|---|---|
| [工程开发通用标准](立项/AIrules/工程开发通用标准ENGINEERING_STANDARD_ENHANCED_v2.1.md) · [ADR-001](docs/ADR-001-技术栈与ECS边界.md) | 标准按正文 v2.4，§13.6 优先于语言惯例；ADR 说明本次选型、类职责和验证边界 |
| [EntityID](src/core/ECS/EntityID.cs) · [StagePositionComponent](src/core/ECS/StagePositionComponent.cs) | 逻辑身份与不可变世界坐标，不依赖 Godot 节点或视口 |
| [ECSWorld](src/core/ECS/ECSWorld.cs) · [StageSnapshotSystem](src/core/ECS/StageSnapshotSystem.cs) | `addEntity` / `setPosition` 是写入口；`capture` 按 ID 排序并复制快照 |
| [Godot 工程](src/desktop/project.godot) · [主场景](src/desktop/ProbeScene.tscn) · [ProbeScene](src/desktop/ProbeScene.cs) · [StageView](src/desktop/StageView.cs) | `_Ready` 装配夹具；`showSnapshot` 接收快照，`_Draw` 只绘制 |
| [样片说明](docs/样片-霓虹交锋.md) · [NeonDuelTake](src/core/Samples/NeonDuelTake.cs) · [几何测试](tests/core/NeonDuelTake.test.cs) | 原片来源、三次动作与验收；`DuelActorTrack.sample` 按秒取姿态，测试确认接触和落空间距 |
| [双人场景](src/desktop/samples/neon-duel/NeonDuel.tscn) · [播放与采集](src/desktop/samples/neon-duel/NeonDuelScene.cs) · [舞台](src/desktop/samples/neon-duel/NeonDuelStage.cs) · [灯光](src/desktop/samples/neon-duel/StageLight.gdshader) | 音频时钟预览或按帧号录制；绘制骨架、剑轨及对应接触特效 |
| [DuelSound](src/desktop/samples/neon-duel/DuelSound.cs) · [旋律片段](src/desktop/samples/neon-duel/melody.wav) | 由单声道 PCM 计算频谱；预览与导出共用旋律、砸地声、格挡声和挥空气声的混音 |
| [双人导出](scripts/duel-film.ps1) · [媒体校验](tests/media/check-duel.py) | 完整解码、核对帧时间戳，比较编码前后的两处接触标记；合格后才将临时 MP4 命名为成片 |
| [工作台启动](workbench.cmd) · [工作台场景](src/desktop/workbench/MotionWorkbench.tscn) · [正式评审指南](docs/motion-reviews/README.md) | 双击进入正式评审；六段动作范围、观察重点、意见位置和备份方式 |
| [MotionWorkbench](src/desktop/workbench/MotionWorkbench.cs) · [控件布局](src/desktop/workbench/MotionWorkbench.Layout.cs) · [WorkbenchStyle](src/desktop/workbench/WorkbenchStyle.cs) · [图标与许可](src/desktop/workbench/icons/) | 同一控制器负责动作选择、播放及逐帧意见；布局与样式不写存储 |
| [MotionReviewClip](src/core/Samples/MotionReviewClip.cs) · [MotionReviewStage](src/desktop/workbench/MotionReviewStage.cs) · [DuelActorDrawing](src/desktop/samples/neon-duel/DuelActorDrawing.cs) | 按源帧取单人姿态，画握点、脚位和可选剑尖轨迹；与双人舞台共用角色画法 |
| [MotionReviewFile](src/data/MotionReviewFile.cs) · [评审数据测试](tests/core/MotionReview.test.cs) · [窗口回归](tests/desktop/workbench-flow.gd) | `save` 按动作和修订保存；数据测试覆盖备份与冲突，窗口测试在独立目录写入和重开 |
| [核心项目](src/core/FlashManFight.Core.csproj) · [数据项目](src/data/FlashManFight.Data.csproj) · [桌面项目](src/desktop/FlashManFight.Desktop.csproj) · [解决方案](src/desktop/FlashManFight.Desktop.sln) | 桌面宿主引用核心与数据层，数据层引用核心；核心与数据层均不引用 Godot |
| [核心契约测试](tests/core/ECSWorld.test.cs) · [测试项目](tests/core/FlashManFight.Core.Smoke.csproj) | 脱离引擎验证身份、排序、写入错误和快照隔离 |
| [命令入口](scripts/fight.cmd) · [命令分派](scripts/dev.ps1) · [媒体探针](scripts/media-probe.ps1) | 构建、测试、运行和录制；录制后完整解码并检查首帧三处标记 |
| [环境隔离](scripts/environment.ps1) · [安装脚本](scripts/setup.ps1) · [工具锁](config/toolchain-lock.json) | `AssertProjectPath` 拒绝系统盘和越界路径；下载后先校验摘要再解包 |
| [SDK 锁](global.json) · [NuGet 源](NuGet.Config) · [环境说明](.env.example) | 选择固定 SDK，只从便携 Godot 的包目录还原，不需填写凭据 |
| [C# 风格](.editorconfig) · [编译策略](Directory.Build.props) · [换行约定](.gitattributes) | 编译时检查命名，`test` 复核 Allman 格式 |
| [忽略规则](.gitignore) · [Skill 清单](SKILLS_USED.md) | 工具、缓存、构建产物及样片不入库；运行与测试无需 Agent Skill |

```mermaid
flowchart TD
    Desktop[src/desktop · 桌面宿主] -->|编译引用| Core[src/core · ECS 与样片姿态]
    Desktop -->|读写评审| Data[src/data · 意见存储]
    Data -->|动作定义与来源修订| Core
    Tests[tests/core · 契约测试] -->|编译引用| Core
    Tests -->|编译引用| Data
    Scripts[scripts · 本地命令] -->|隔离目录、写入后重开| Flow[tests/desktop · 窗口回归]
    Flow -->|加载场景、发控件信号| Desktop
    Scripts -->|读取版本与摘要| Config[config · 工具锁]
    Scripts -->|构建、启动与录制| Desktop
    Scripts -->|运行| Tests
    Scripts -->|比对成片与原始帧、混音| Media[tests/media · 双人样片验片]
    Scripts -->|调用校验器| Rules[立项 · 文档及规则包]
    Core -. 舞台快照或只读角色姿态 .-> Desktop
```

实线从使用方指向依赖方，标注区分编译引用和命令调用。虚线仅表示数据去向：核心返回快照，由宿主传给视图，不存在核心对宿主的反向引用。

| 模块 | 职责与对外入口 | 依赖 | 改动后检查 |
|---|---|---|---|
| `src/core` | ECS 世界只由 `ECSWorld` 写入；样片姿态和单人切片只读 | .NET 标准库 | 核心契约、同源帧姿态、宿主预览及录制 |
| `src/data` | `MotionReviewFile` 校验文件与修订，保存结论、帧意见、每日备份 | 核心、.NET 标准库 | `MOTION_REVIEW_DATA_OK` |
| `src/desktop` | 三个独立入口：三标记、双人样片、单人评审；不持有可跨层写入的世界 | 核心、数据层、Godot .NET | 三场景启动、GPU 窗口及双人出片 |
| `tests/core` | ECS、双人几何、切片和数据层的契约检查 | 核心、数据层 | `test` 中的 `CORE_SMOKE_OK` |
| `tests/desktop` | 在两个独立进程读取和编辑单人意见，不碰正式记录 | 工作台场景、Godot | `test` 中的 `MOTION_WORKBENCH_OK` |
| `tests/media` | 校验双人样片的像素、音频和时间戳 | Python 标准库、FFmpeg、ffprobe | `duel-film` 中的 `DUEL_FILM_OK` |
| `scripts` | `fight.cmd` 统一安装、启动及验证 | 工具锁、宿主、测试、立项校验器 | `setup`、`doctor`、`test`、`media`、`duel-film` |
| `config` | 固定工具下载来源、摘要及入口 | 无程序模块 | 包校验、离线还原与工具落盘 |
| `立项` | 设计约束、规则注册表、校验器 | Python；规则校验另需 PyYAML | 两项立项校验、相关用例审定；运行时不加载规则草案 |

## 立项与评审入口

| 路径 | 职责 | 关联入口 |
|---|---|---|
| [立项/项目立项书.md](立项/项目立项书.md) | 产品范围、技术候选、执行边界与阶段验收 | 需求汇编、研究索引 |
| [立项/需求与规则汇编.md](立项/需求与规则汇编.md) | 原始需求追溯及 16 份主题规则索引 | rules、AIrules |
| [立项/资料与研究索引.md](立项/资料与研究索引.md) | 历史参考材料、外部依据与证据边界 | 历史工程仅作参考 |
| [立项/AIrules/README.md](立项/AIrules/README.md) | 结构化规则包、工程标准与评审入口 | 注册表、模板、Schema、验收矩阵 |
| [框架搭建前置评估](立项/框架搭建前置评估.md) | 2026-11-26 的前置条件和技术验证建议 | 本次实测另见 ADR-001 |
| [CHANGELOG.md](CHANGELOG.md) | 立项与工程变更 | 最近更改摘要、提交与验证 |

`scratch/` 存历史立项评审、隔离测试意见、运行日志及可重建样片；`.runtime/` 存安装包、依赖和临时目录。**正式动作意见**在 `docs/motion-reviews/<修订>/`，不是缓存；只有[目录说明](docs/motion-reviews/README.md)和[忽略规则](docs/motion-reviews/.gitignore)入库。规则包校验只读取包内文件，历史资料链接用于人工追溯。

## 本轮规则设计入口

| 文件 | 职责 |
|---|---|
| [决策流水线](立项/AIrules/10_决策流水线.md) | 音乐输入、试算回退、无解提案与阶段范围 |
| [状态机](立项/AIrules/11_状态机.md) | 动作阶段、候选、修订与确认事件 |
| [首轮纸面用例](立项/AIrules/12_首轮纸面用例.md) | 格挡、落空、缺资产及镜像对阵的预期 |

## 2026-11-26设计修订入口

| 文件 | 本轮职责 |
|---|---|
| [业界参考与设计候选](立项/业界参考与先进经验.md) | 来源、推论、换皮适配及离线录制条件 |
| [术语第12节](立项/AIrules/00_术语与单位.md#12-时间误差的三个测量对象) | 三类时间误差定义与候选限值 |
| [纸面用例](立项/AIrules/12_首轮纸面用例.md) | 固定几何/时间输入、独立预期及N01–N04 |

当前规则包为1.1.2-draft，15条规则、19个检查项；13条structured、2条draft，全部planned。第2轮评审意见为历史快照，当前状态以AIrules入口为准。

## 游戏扩展储备

[游戏概念验证方案](立项/游戏概念验证方案.md)归入 E 扩展阶段，游戏平台和玩法届时另行审定。当前 A–D 围绕桌面短视频创作主线推进。

## 离线输出规格

[立项书§3.4](立项/项目立项书.md#34-离线成片画幅清晰度与高帧率)定义浏览器横版、手机竖版、1080p/4K UHD和60/120 FPS八档离线输出。[验收矩阵§8](立项/AIrules/30_验收矩阵.md#8-离线输出预设验收设计)跟踪逐档媒体、构图、播放兼容性和性能，当前均未测试。


## YOMI Hustle 游戏参考

[游戏方案第10节](立项/游戏概念验证方案.md#10-yomi-hustle-重点参考2026-11-26)记录开发者教程依据、候选机制与音乐锚点关系，归属E扩展阶段。
