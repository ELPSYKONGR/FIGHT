# FlashManFight 文件索引

更新日期 2026-12-18。运行入口见 [README](README.md)，工程约束见 [AGENTS.md](AGENTS.md)。

## 文件管理大纲

| 内容 | 归属 | 维护边界 |
|---|---|---|
| 启动、导航、协作、历史 | 根目录 | README 讲启动，本文指路，AGENTS 规定协作和检查，CHANGELOG 记录工程变更与验证结果 |
| 产品范围与规则 | `立项/` | 记录需求、规则、验收和审定状态。单次观察不能直接改变规则 |
| 架构与设计 | `docs/` | 架构说明分层和调用，设计定稿保存可复用参数，研究报告注明建议与证据边界 |
| 实现与验证 | `src/`、`tests/`、`scripts/`、`config/`、`tools/` | 模块 README 只写职责、接口、依赖与操作方式 |
| 共享素材与正式分析 | `reference/` | 视频、FBX 用 Git LFS。视频成果放 `analysis/mov-output/`，文字原文放 `text-description/`，文字学习成果放 `analysis/text-output/` |
| 工作资料与归档 | `scratch/<主题>/` | 默认由 Git 忽略。指定的归档原片、历史记录和分析脚本随仓库保存。缓存、日志和临时导出保留在本机 |
| 便携运行环境 | `.runtime/` | 工具、依赖与缓存由工程脚本维护 |

仓库内的文档链接应指向随仓库分发的文件。经核验后需要长期采用的结论写入对应模块，其他入口用链接指向它。

## 按职责定位

[核心问题](docs/核心问题.md)列出现阶段待验证的问题。[场景目录](src/desktop/experiments/README.md)提供运行入口。

| 要查的问题 | 目录说明 |
|---|---|
| 需求与路线 | [视频版需求 1.2（主线）](docs/视频版需求-1.2.md) · [游戏版需求 1.2（储备）](docs/游戏版需求-1.2.md) · [独立路线图 1.2](docs/路线图-1.2.md) |
| 创作与验证 | [审美宪章](reference/analysis/审美宪章.md) · [规则卡模板](reference/analysis/规则卡模板.md) · [首轮实验与回归考题](reference/analysis/首轮实验与回归考题.md) |
| 分层、依赖与关键调用 | [架构总览](docs/ARCHITECTURE.md) · [类与函数](docs/当前架构-类与函数.md) · [工程经验](LESSONS.md) |
| 核心状态、编排与投影 | [核心层](src/core/README.md) · [ECS](src/core/ECS/README.md) · [双人编排](src/core/Duel/README.md) · [3D 重定向](src/core/Motion3D/README.md) |
| 数据与画面 | [数据层](src/data/README.md) · [桌面宿主](src/desktop/README.md) · [公共绘制](src/desktop/drawing/README.md) · [独立场景](src/desktop/experiments/README.md) |
| 启动、检查与协作 | [便携工具链](scripts/README.md) · [核心测试](tests/core/README.md) · [提交说明模板](.github/pull_request_template.md) |
| 参考视频分析 | [规则、流程与成果目录](reference/analysis/README.md) · [动作描述与跨片学习](reference/analysis/learn.md) · [剧本与交互](reference/analysis/剧本与交互.md) · [视频分析索引](reference/analysis/mov-output/视频分析索引.xlsx) |
| 视频逐片研究 | [六视角与复核入口](reference/analysis/mov-output/研究所记录.md) · [逐路径校验](reference/analysis/mov-output/全库核对.tsv) · [短枪](reference/analysis/动作规律/短枪.md) · [线端重物](reference/analysis/动作规律/线端重物.md) · [弓箭](reference/analysis/动作规律/弓箭.md) · [重型枪械](reference/analysis/动作规律/重型枪械.md) |
| 文字参考学习 | [四库原文、恢复方法与许可](reference/text-description/github/README.md) · [子模块配置](.gitmodules) · [文字分析索引](reference/analysis/text-output/文字分析索引.xlsx) · [守线对照](reference/analysis/text-output/守线-接触与落空.md) · [单篇笔记](reference/analysis/text-output/README.md) · [文字与画面对照](reference/analysis/learn.md#怎样结合文字与画面) |
| 四库交手研究 | [四库结论与实验](reference/analysis/text-output/四库交手研究.md) · [逐文件解析](reference/analysis/text-output/逐文件解析.tsv) · [八份明细说明](reference/analysis/text-output/四库交手研究.md#明细与复核方法) · [棍棒](reference/analysis/动作规律/棍棒.md) · [锤](reference/analysis/动作规律/锤.md) · [鞭](reference/analysis/动作规律/鞭.md) |
| 编排与编辑工作流 | [动作编排与导演工作台研究报告](docs/FlashManFight-动作编排与导演工作台研究报告.md) |
| 产品设计与证据 | [立项资料](立项/README.md) · [主题规则](立项/rules/README.md) · [可执行规则包](立项/AIrules/README.md) |

## 目录说明

| 子目录 | 分说明文档 | 职责概要 |
|---|---|---|
| `src/` | [src/README.md](src/README.md) | 纯 C# 核心、数据层与 Godot .NET 桌面宿主源码 |
| `tests/` | [tests/README.md](tests/README.md) | 核心契约测试、桌面回归与媒体检查 |
| `scripts/` | [scripts/README.md](scripts/README.md) | 便携工具链安装、构建、测试与启动入口 |
| `config/` | [config/README.md](config/README.md) | 便携工具锁与仓库级通用配置 |
| `docs/` | [docs/README.md](docs/README.md) | 框架总览、ADR、类与函数调用链、角色/武器定稿 |
| `立项/` | [立项/README.md](立项/README.md) | 立项书、需求汇编、AIrules 与主题规则草案 |
| `reference/` | [参考资料分析](reference/analysis/README.md) | 共享视频、文字、FBX、分析方法与成果 |
| `tools/` | [动作工作台](tools/motion3d-workbench/README.md) | 独立工具及其使用说明 |

## 工程入口与职责

| 路径 | 职责与入口 |
|---|---|
| [单人运动](src/core/Solo/README.md) · [场景](src/desktop/experiments/solo-motion/README.md) · [契约](tests/core/README.md) | 动作状态、姿态求解、投影和回放 |
| [EntityID](src/core/ECS/EntityID.cs) · [StagePositionComponent](src/core/ECS/StagePositionComponent.cs) | 实体身份与不可变位置 |
| [ECSWorld](src/core/ECS/ECSWorld.cs) · [StageSnapshotSystem](src/core/ECS/StageSnapshotSystem.cs) | `addEntity`、`setPosition` 写入；`capture` 返回排序且隔离的只读快照 |
| [双人动作与编排核心](src/core/Duel/) | 姿态插值、动作块编排和接触检查 |
| [3D 转 2D 重定向与武器分析核心](src/core/Motion3D/) | `Motion3DClip`、`Motion3DRetarget`、`Motion3DWeaponAnalyzer`（3D 骨骼运动学 + 资产线索自动识别武器类型与特效策略） |
| [ProbeScene](src/desktop/ProbeScene.cs) · [StageView](src/desktop/StageView.cs) · [主场景](src/desktop/ProbeScene.tscn) · [Godot 工程](src/desktop/project.godot) | 三标记夹具及只读绘制 |
| [公共武器绘制](src/desktop/drawing/) | 按武器定稿绘制外形与轨迹 |
| [双人音乐编排场景](src/desktop/experiments/duel-choreo/) | 播放编排结果、采帧并生成音轨 |
| [原 FBX 3D 转 2D 同屏对比场景](src/desktop/experiments/motion3d-demo/) | `Motion3DFbx`、`Motion3DDemoScene`：原生加载 FBX 模型与动作，自动识别武器类型并左右同屏实时对比 3D 原模型与 2D 火柴人 |
| 本地动作素材与工作台 | `reference/fbx-library/` 存放 FBX 副本、总索引和片段表；根目录 `启动动作工作台.cmd` 启动 `tools/motion3d-workbench/`，其中 `fbx_viewer.gd` 负责读文件、选片、骨架与 3D 预览 |
| [关键帧场景](src/desktop/experiments/README.md) | 姿态采样、几何求解与绘制 |
| [核心项目](src/core/FlashManFight.Core.csproj) · [数据项目](src/data/FlashManFight.Data.csproj) · [桌面项目](src/desktop/FlashManFight.Desktop.csproj) · [解决方案](src/desktop/FlashManFight.Desktop.sln) | 核心与数据层无 Godot 依赖；数据层为空占位 |
| [ECS 契约](tests/core/ECSWorld.test.cs) · [双人编排契约](tests/core/DuelChoreographerTests.cs) · [测试项目](tests/core/FlashManFight.Core.Smoke.csproj) | 仅引用核心，验证 ECS、双人物理守恒、接触精度与跨歌曲重排复用 |
| [统一入口](scripts/fight.cmd) · [命令分派](scripts/dev.ps1) | setup、doctor、build、test、run、editor、media |
| [环境隔离](scripts/environment.ps1) · [安装](scripts/setup.ps1) · [媒体探针](scripts/media-probe.ps1) | 便携路径、哈希检查与三标记录制校验 |
| [工具锁](config/toolchain-lock.json) · [SDK 锁](global.json) · [NuGet 源](NuGet.Config) · [环境说明](.env.example) | 固定工具与本地依赖来源 |
| [格式](.editorconfig) · [编译约束](Directory.Build.props) · [换行](.gitattributes) · [忽略规则](.gitignore) · [Skill 清单](SKILLS_USED.md) | 编译与仓库卫生 |

依赖方向见[架构总览](docs/ARCHITECTURE.md)，各目录的验证要求见[工程规范](AGENTS.md)。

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
