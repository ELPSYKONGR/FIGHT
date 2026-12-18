# FlashManFight 多 AI 协同开发规范（AGENTS.md）

本文件面向共同维护与开发 `FlashManFight` 的所有 AI 代理与人类协作者，用于统一工程红线、目录边界、提交门禁与文档同步义务，防止多线并行时互相破坏基线。

项目架构决策以 [ADR-001](docs/ADR-001-技术栈与ECS边界.md) 为准，立项与规则约束以 [规则包入口](立项/AIrules/README.md) 为准，工程标准以 [工程开发通用标准 §13.6](立项/AIrules/工程开发通用标准ENGINEERING_STANDARD_ENHANCED_v2.1.md)（正文 v2.4）为准。

---

## 1. 环境与工具链红线

- **唯一入口**：统一通过 `.\scripts\fight.cmd <command>` 执行构建、测试与运行。独立场景通过便携编辑器选择。
- **禁止污染环境**：严禁调用系统全局 `dotnet`、`godot`、`python` 或修改全局 `PATH`；所有工具、缓存、NuGet 还原源与临时产物必须留在工程盘的 `.runtime/` 与 `scratch/` 内。
- **禁止跳过校验**：严禁修改 `config/toolchain-lock.json` 绕过归档 SHA-256 校验，严禁私自放宽 `.editorconfig` 或测试门禁以“通过检查”。

---

## 2. Git、分支与大文件约束

- **禁止全量暂存**：严禁执行 `git add .` 或 `git add -A`，必须按显式路径 `git add <file>` 暂存自己的改动，防止误提交未跟踪素材或临时文件。
- **二进制与素材隔离**：
  - 项目参考素材放在 `reference/`，其中 MP4 和 FBX 由 Git LFS 管理。临时采样、渲染输出和日志放在 `scratch/`，由 Git 忽略。
  - 专用素材、逐帧笔记、临时脚本和导出视频按主题归入 `scratch/<主题>/`。未经主持人明确指定，不向 `docs/` 提交大体积媒体文件。
  - 各类文档按 [文件管理大纲](FILE_INDEX.md#文件管理大纲) 分工。正式文档不依赖本地临时目录，变更记录只保留工程改动和验证摘要。
- **分支策略**：
  - 不再向历史分支 `feat/portable-ecs-probe` 继续堆叠无关特性。
  - 新功能或重构按主题切短生命周期分支（例如 `feat/motion-ir`、`feat/basic-motion-graph`、`fix/<topic>`），由主持人审定后合并。

---

## 3. 架构分层与编码规范

- **严格分层（ADR-001）**：
  - `src/core` 与 `src/data` **严禁**引用 Godot 程序集。
  - 新的动作中间表示、姿态图、重定向算法、几何与接地断言，应优先落入 `src/core` 并配套 `tests/core` 无引擎契约测试；不再继续在 `src/desktop` 的 `Node2D` 中堆叠复杂纯计算逻辑。
  - 表现层（`src/desktop`）只能读取快照或只读姿态，不得跨层回写 `ECSWorld`。
- **C# 命名与格式（§13.6）**：
  - 类型、属性、局部函数：`PascalCase`（缩写 `ECS`、`ID` 全大写）。
  - 自有类方法：`camelCase`；实例字段：`m_` 前缀；静态字段：`s_` 前缀；常量：`UPPER_SNAKE`。
  - 花括号采用 **Allman** 风格；Godot 生命周期重写（`_Ready`、`_Draw`、`_Process` 等）豁免。
  - 提交前必须通过 `dotnet format whitespace --verify-no-changes`。
- **立项文档术语约束**：
  - `立项/` 下任何 `.md` 文件都会被 `check_docs.py` 扫描；严禁使用禁用词（如“评审”须写作“审定（主持人）/ 核验（AI）/ 检查（脚本）”，历史引用须使用白名单短语）。

---

## 4. 目录边界与多 AI 职责划分

多 AI 并行时，应按目录边界明确当次任务的所有权，不顺手重构他人负责区域或无关旧代码：

| 区域 | 职责范围 | 改动后最低验证 |
|---|---|---|
| `src/core` · `tests/core` | 纯 C# ECS 与核心契约 | `.\scripts\fight.cmd test` |
| `src/data` | 空数据层占位，不承载旧动作意见存储 | `.\scripts\fight.cmd test`，构建 0 警告 0 错误 |
| `src/desktop/ProbeScene.cs` · `StageView.cs` | ECS 快照展示与三标记探针 | `.\scripts\fight.cmd test`（含 `DESKTOP_SMOKE_OK`） |
| `src/desktop/drawing` | 角色定稿共用的光剑绘制代码，严禁误删 | `.\scripts\fight.cmd test`，并检查两套独立场景 |
| `src/desktop/experiments/saber-flow` · `saber-flow-v2` | 独立关键帧场景及几何断言 | `.\scripts\fight.cmd test` + 对应场景 `check` |
| `立项/` · `docs/` | 规则包、设计文档、架构图与索引 | `.\scripts\fight.cmd test`（含 `check_docs.py` 与 `validate_rules.py`） |

---

### 文字参考学习

分析参考资料或开展创作前，先读 [learn.md](reference/analysis/learn.md) 与 [审美宪章](reference/analysis/审美宪章.md)，检查 [文字参考目录](reference/text-description/) 有无新增或修订的原文。保留原文，按[文字学习流程](reference/analysis/text-output/README.md)更新单篇笔记与索引。区分原文明说、解读、创作补充和实测结果。把理解变化、反例和待验证问题同步到学习记录、[规则卡模板](reference/analysis/规则卡模板.md)及相关专题。

### 视频分析

分析视频前先读 [learn.md](reference/analysis/learn.md) 与 [审美宪章](reference/analysis/审美宪章.md)。按[视频版需求](docs/视频版需求-1.2.md)验收当前作品，[游戏版需求](docs/游戏版需求-1.2.md)留作扩展。按[路线图](docs/路线图-1.2.md)并行推进创作与研究。素材可全库浏览，正式专题聚焦 1–2 个问题，以可运行产出收尾，连续两次无产出即暂停新专题。原创成片交付前完成去源检查。每次新增或修订分析时，在对应视频的结果目录维护 `动作描述与提示词.md`，同步将新证据、反例与待验证问题记入学习记录与规则卡。区分原片观察、创作选择与实际生成结果。

按[身体与武器分表](reference/analysis/learn.md#身体和武器分开积累)记录身体通用动作和持械共性。每种武器独立维护对身体的影响与自身动作，分别说明代码控制、提示词控制及核验方法。

每次分析或创作复盘时，按[剧本与交互](reference/analysis/剧本与交互.md)提炼角色的选择与后果。优秀交互和对打要能回到原片，写清值得借用的原因、相反解释与原创改写。单片证据放在对应结果目录，跨片技巧、反例和实测反馈更新到专题页，理解变化记入 `learn.md`。

### 角色与武器设计目录

- `docs/role-design/` 和 `docs/weapon-design/` 采用平铺管理，目录内不得创建子文件夹。每个角色或武器对应一份 Markdown，直接以角色名或武器名命名为 `<角色名>.md` 或 `<武器名>.md`，配图与文档同级。
- 这两个目录的分说明统一维护在 [docs/README.md](docs/README.md) 的「角色与武器设计目录管理」一节。新增、删除或重命名设计文档时，同步更新该处清单、[FILE_INDEX.md](FILE_INDEX.md) 与相关引用。

---

## 5. 提交前强制门禁（Definition of Done）

任一 AI 完成任务准备交付或提交前，**必须全部满足**：

1. **全工程门禁全绿**：运行 `.\scripts\fight.cmd test`，要求 **0 警告、0 错误**，依次通过：
   - 核心契约测试（`CORE_SMOKE_OK`）
   - 立项文档检查（`check_docs.py`）与规则校验（`validate_rules.py`）
   - 全工程 C# 格式检查（`dotnet format whitespace --verify-no-changes`）
   - 桌面探针（`DESKTOP_SMOKE_OK`）
   - **严禁以“原有阻断未改动”为由带着红灯交付**；若发现上游红灯，先报备主持人并优先修复基线。
2. **专项检查补齐**：改动公共绘制或保留的 `saber-flow`、`saber-flow-v2` 场景时，必须补跑对应场景现有 `check` 并记录结果。
3. **文档同步义务**：
   - 在 [CHANGELOG.md](CHANGELOG.md) 顶部追加当次改动摘要与验证证据；
   - 新增/删除/重命名入口文件或模块依赖时，同步更新 [FILE_INDEX.md](FILE_INDEX.md)；
   - 新增或变更场景入口与调用链时，同步更新 [docs/当前架构-类与函数.md](docs/当前架构-类与函数.md)。
4. **交接清晰**：在回复中列出已修改文件、实际运行过的验证命令与结果，以及需要主持人拍板的未决问题（不替主持人做范围或产品决策）。
