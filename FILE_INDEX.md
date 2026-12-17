# FlashManFight 文件索引

更新日期：2026-12-17。运行入口见 [README](README.md)，工程约束见 [AGENTS.md](AGENTS.md)。

## 按职责定位

[核心问题](docs/核心问题.md)集中记录现阶段待验证的问题。[全部试作](src/desktop/experiments/README.md)包含可运行场景、Flow 校样和退役试作。

| 要查的问题 | 目录说明 |
|---|---|
| 分层、依赖与关键调用 | [架构总览](docs/ARCHITECTURE.md) · [类与函数](docs/当前架构-类与函数.md) · [工程经验](LESSONS.md) |
| 核心状态、编排与投影 | [核心层](src/core/README.md) · [ECS](src/core/ECS/README.md) · [双人编排](src/core/Duel/README.md) · [3D 重定向](src/core/Motion3D/README.md) |
| 数据与画面 | [数据层](src/data/README.md) · [桌面宿主](src/desktop/README.md) · [公共绘制](src/desktop/drawing/README.md) · [独立场景](src/desktop/experiments/README.md) |
| 启动、检查与协作 | [便携工具链](scripts/README.md) · [核心测试](tests/core/README.md) · [提交说明模板](.github/pull_request_template.md) |
| 产品设计与证据 | [立项资料](立项/README.md) · [主题规则](立项/rules/README.md) · [可执行规则包](立项/AIrules/README.md) |
| 参考视频分析 | [规则与流程](reference/analysis/README.md) · [视频分析索引](reference/analysis/output/视频分析索引.xlsx) · [阿尔法 vs 伞全片解析](reference/analysis/output/01_阿尔法vs伞_BV1JZ4y1G742/analysis_summary.md) · [逐帧查看](reference/analysis/output/01_阿尔法vs伞_BV1JZ4y1G742/index.html) · [重建与声音对照](reference/analysis/output/01_阿尔法vs伞_BV1JZ4y1G742/review.html) |
| 确定下一段样片如何验证 | [动作编排与导演工作台研究报告](docs/FlashManFight-动作编排与导演工作台研究报告.md)，含参考片取样、代码差距及验收方案 |

## 一级业务子目录分说明（总-分 MD 两跳入口）

| 子目录 | 分说明文档 | 职责概要 |
|---|---|---|
| `src/` | [src/README.md](src/README.md) | 纯 C# 核心、数据层与 Godot .NET 桌面宿主源码 |
| `tests/` | [tests/README.md](tests/README.md) | 核心契约测试、桌面回归与媒体检查 |
| `scripts/` | [scripts/README.md](scripts/README.md) | 便携工具链安装、构建、测试与启动入口 |
| `config/` | [config/README.md](config/README.md) | 便携工具锁与仓库级通用配置 |
| `docs/` | [docs/README.md](docs/README.md) | 框架总览、ADR、类与函数调用链、角色/武器定稿 |
| `立项/` | [立项/README.md](立项/README.md) | 立项书、需求汇编、AIrules 与主题规则草案 |

## 工程入口与职责

[动作状态机](src/core/Solo/ActionFlow.cs) → [六分支预览](src/core/Solo/ActionPreview.cs) → [同屏绘制](src/desktop/experiments/solo-motion/SoloMotionScene.Branches.cs)。`solo` 后按 3 查看，`branch-media` 导出，[分支契约](tests/core/ActionFlowTests.cs) 随 `test` 执行。

[单人运动核心](src/core/Solo/README.md) · [场景](src/desktop/experiments/solo-motion/README.md) · [测试](tests/core/SoloMotionTests.cs) 由 `solo`、`solo-media` 和 `test` 分别启动。

`reversal` 与 `reversal-media` 复用单人场景，播放和导出[反向启动复现](src/core/Solo/ReversalMotion.cs)。[契约测试](tests/core/ReversalMotionTests.cs) 检查支撑脚锁定、骨长和换向顺序。

单人原片对照由 [sparky.ps1](scripts/sparky.ps1) 启动 [SparkyStudyScene](src/desktop/experiments/solo-motion/SparkyStudyScene.tscn)。[标注轨道](src/core/Solo/SparkyTrack.cs) → [求解](src/core/Solo/SparkyStudy.cs) → [绘制与轮廓统计](src/desktop/experiments/solo-motion/SparkyStudyScene.cs)。[契约测试](tests/core/SparkyStudyTests.cs) 无需视频。

| 路径 | 职责与入口 |
|---|---|
| [EntityID](src/core/ECS/EntityID.cs) · [StagePositionComponent](src/core/ECS/StagePositionComponent.cs) | 实体身份与不可变位置 |
| [ECSWorld](src/core/ECS/ECSWorld.cs) · [StageSnapshotSystem](src/core/ECS/StageSnapshotSystem.cs) | `addEntity`、`setPosition` 写入；`capture` 返回排序且隔离的只读快照 |
| [双人动作与编排核心](src/core/Duel/) | `StickPose`、`StickRig`、`MonotoneCurve`、`SaberDuelLibrary`（对标样片中段的 6 块高张力交手积木 + 4 块步法桥接）、`DuelChoreographer`、`DuelVerifier` |
| [3D 转 2D 重定向与武器分析核心](src/core/Motion3D/) | `Motion3DClip`、`Motion3DRetarget`、`Motion3DWeaponAnalyzer`（3D 骨骼运动学 + 资产线索自动识别武器类型与特效策略） |
| [ProbeScene](src/desktop/ProbeScene.cs) · [StageView](src/desktop/StageView.cs) · [主场景](src/desktop/ProbeScene.tscn) · [Godot 工程](src/desktop/project.godot) | 三标记夹具及只读绘制 |
| [公共武器绘制](src/desktop/drawing/) | [ReferenceSaberDrawing](src/desktop/drawing/ReferenceSaberDrawing.cs)（光剑与大扇面残影）· [GreatswordDrawing](src/desktop/drawing/GreatswordDrawing.cs)（无特效冷兵器重剑） |
| [双人音乐编排场景](src/desktop/experiments/duel-choreo/) | `DuelChoreoScene`、`DuelAudioSynth`：实时切换原片还原（Song A）与新音乐重编排（Song B）并导出同源带声视频 |
| [原 FBX 3D 转 2D 同屏对比场景](src/desktop/experiments/motion3d-demo/) | `Motion3DFbx`、`Motion3DDemoScene`：原生加载 FBX 模型与动作，自动识别武器类型并左右同屏实时对比 3D 原模型与 2D 火柴人 |
| 本地动作素材与工作台 | `reference/fbx-library/` 存放 FBX 副本、总索引和片段表；根目录 `启动动作工作台.cmd` 启动 `tools/motion3d-workbench/`，其中 `fbx_viewer.gd` 负责读文件、选片、骨架与 3D 预览 |
| [SaberFlow](src/desktop/experiments/saber-flow/) · [SaberFlowV2](src/desktop/experiments/saber-flow-v2/) | 各含场景、控制器、Keys、Rig、Check；独立动作串接与几何检查 |
| [核心项目](src/core/FlashManFight.Core.csproj) · [数据项目](src/data/FlashManFight.Data.csproj) · [桌面项目](src/desktop/FlashManFight.Desktop.csproj) · [解决方案](src/desktop/FlashManFight.Desktop.sln) | 核心与数据层无 Godot 依赖；数据层为空占位 |
| [ECS 契约](tests/core/ECSWorld.test.cs) · [双人编排契约](tests/core/DuelChoreographerTests.cs) · [测试项目](tests/core/FlashManFight.Core.Smoke.csproj) | 仅引用核心，验证 ECS、双人物理守恒、接触精度与跨歌曲重排复用 |
| [统一入口](scripts/fight.cmd) · [命令分派](scripts/dev.ps1) | setup、doctor、build、test、run、editor、media |
| [环境隔离](scripts/environment.ps1) · [安装](scripts/setup.ps1) · [媒体探针](scripts/media-probe.ps1) | 便携路径、哈希检查与三标记录制校验 |
| [工具锁](config/toolchain-lock.json) · [SDK 锁](global.json) · [NuGet 源](NuGet.Config) · [环境说明](.env.example) | 固定工具与本地依赖来源 |
| [格式](.editorconfig) · [编译约束](Directory.Build.props) · [换行](.gitattributes) · [忽略规则](.gitignore) · [Skill 清单](SKILLS_USED.md) | 编译与仓库卫生 |

## 模块依赖

```mermaid
flowchart TD
    Desktop[src/desktop] --> Core[src/core · ECS、Duel、Motion3D、Solo]
    Desktop --> Data[src/data · 空占位]
    Data --> Core
    Tests[tests/core] --> Core
    Scripts[scripts · 便携入口] --> Desktop
    Scripts --> Tests
    Scripts --> Config[config · 工具锁]
    Scripts --> Rules[立项 · 文档与规则校验]
    Samples[桌面动作试作] --> Drawing[drawing · 光剑与重剑绘制]
    Core -. 只读快照 .-> Desktop
```

实线表示编译或命令依赖，虚线表示数据流。两套试作位于桌面程序集，不写入 ECS；公共绘制仅依赖 Godot 与标准库。

| 模块 | 改动后验证 |
|---|---|
| 核心、数据、桌面、测试 | `fight.cmd test`：契约、两项立项校验、编译、格式、桌面探针 |
| 公共绘制与两套试作 | `fight.cmd test`，另运行现有场景 `check` |
| 脚本、工具锁 | 对应命令与 `fight.cmd test`；不得放宽哈希或格式门禁 |

## 设计与规则资产

角色与武器设计文档按对象名称命名，直接放在对应目录中。 [目录管理与文件清单](docs/README.md#角色与武器设计目录管理)

| 入口 | 内容 |
|---|---|
| [RedStickman](docs/role-design/RedStickman.md) · [Lightsaber](docs/weapon-design/Lightsaber.md) · [Greatsword](docs/weapon-design/Greatsword.md) | 角色与武器定稿（含无特效重剑比例规范）、图像及动作约束 |
| [ADR-001](docs/ADR-001-技术栈与ECS边界.md) · [当前架构](docs/当前架构-类与函数.md) | 分层决策与当前调用链 |
| [立项书](立项/项目立项书.md) · [需求汇编](立项/需求与规则汇编.md) · [资料索引](立项/资料与研究索引.md) | 目标、需求溯源与历史依据 |
| [规则包](立项/AIrules/README.md) · [主题规则](立项/rules/) | 注册表、模板、工程标准与设计 |
| [决策流水线](立项/AIrules/10_决策流水线.md) · [状态机](立项/AIrules/11_状态机.md) · [纸面用例](立项/AIrules/12_首轮纸面用例.md) | 后续规则实现边界 |
| [游戏概念验证](立项/游戏概念验证方案.md) · [验收矩阵](立项/AIrules/30_验收矩阵.md) | E 阶段储备及离线输出目标 |

光剑试作参考片位于 `reference/01_BV1WV411R7Rk_光剑决斗.mp4`，视频和 FBX 使用 Git LFS。`scratch/` 保存临时脚本、清理核对清单与日志。`.runtime/` 保存工具和缓存。历史改动见 [CHANGELOG](CHANGELOG.md)，退役文件名用于追溯。
