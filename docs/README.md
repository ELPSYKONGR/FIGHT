# docs/ — 架构决策、框架文档与角色武器定稿目录

> 上级总索引：[FILE_INDEX.md](../FILE_INDEX.md)

## 目录职责
沉淀 FlashManFight 的架构总览、技术栈决策（ADR）、当前类与函数调用链，以及角色与武器的美术/比例定稿。

## 内容清单

| 路径 | 职责 | 适用阅读时机 |
|---|---|---|
| [项目需求总结-1.1.md](项目需求总结-1.1.md) | 创作体系总目标、三层架构、两主力 + 一实验线、三层评判与产出止损铁律 | 对齐项目长期目标、路线与验收机制时必读 |
| [核心问题.md](核心问题.md) | 当前需要解决的问题与验收重点 | 确定验证顺序 |
| `ARCHITECTURE.md` | 系统框架总览文档（全局分层、模块边界与子文档入口） | 第一跳了解整体架构 |
| `ADR-001-技术栈与ECS边界.md` | 阶段 A 技术栈选型、ECS 写入权与架构边界决策 | 涉及跨层依赖或技术路线调整时必读 |
| `当前架构-类与函数.md` | 当前已实现类、场景入口与函数调用链真源 | 改动场景入口或调用链后必须同步 |
| `FlashManFight-动作编排与导演工作台研究报告.md` | 动作编排与导演工作台专题研究资料 | 设计自动导演与编排管线时按需查阅 |
| `role-design/` | 角色视觉与骨架比例定稿 | 调整角色绘制与姿态约束时查阅 |
| `weapon-design/` | 武器外观、比例与特效定稿 | 修改武器绘制与特效策略时查阅 |

## 角色与武器设计目录管理

| 目录 | 文档命名 | 当前文件 |
|---|---|---|
| `role-design/` | `<角色名>.md` | [RedStickman.md](role-design/RedStickman.md)、[RedStickman.png](role-design/RedStickman.png) |
| `weapon-design/` | `<武器名>.md` | [Lightsaber.md](weapon-design/Lightsaber.md)、[Lightsaber.png](weapon-design/Lightsaber.png)、[Greatsword.md](weapon-design/Greatsword.md) |

两个目录都采用平铺结构。设计文档和配图直接放在对应目录下，禁止创建子文件夹。本节作为两处目录的分说明，增删或重命名设计文档时同步更新清单、根索引与相关引用。 [项目规范](../AGENTS.md#角色与武器设计目录)

## 边界约定
- 新增或重命名核心模块/场景入口时，需同步更新本目录相关文档与根目录 `FILE_INDEX.md`。
- 默认不向本目录提交体积较大的 MP4/GIF 临时媒体产物（临时导出放 `scratch/`）。
