# src/ — 源码主目录说明

> 上级总索引：[FILE_INDEX.md](../FILE_INDEX.md) | 架构决策：[docs/ADR-001-技术栈与ECS边界.md](../docs/ADR-001-技术栈与ECS边界.md)

## 目录职责
存放 FlashManFight 的全部生产源码，按严格单向依赖分为三层（`desktop → core/data`、`data → core`）。

## 子目录清单

| 子目录 | 职责 | 关键入口 | 依赖边界 |
|---|---|---|---|
| `core/` | 纯 C# 核心逻辑（ECS、双人动作编排、3D 转 2D 重定向与武器分析） | `ECSWorld`、`DuelChoreographer`、`Motion3DRetarget` | 零 Godot 依赖；仅对外暴露只读快照与姿态 |
| `data/` | 数据层程序集（持久化与数据契约） | `FlashManFight.Data.csproj` | 仅可依赖 `core/`，严禁引用 Godot |
| `desktop/` | Godot 4.6.3 .NET 桌面宿主、场景、公共武器绘制与独立动作样片 | `ProbeScene`、`DuelChoreoScene`、`Motion3DDemoScene`、`drawing/` | 消费 `core/` 只读快照与姿态，严禁回写 `ECSWorld` |

## 读写与修改边界
- 所有新增与修改代码必须严格遵循 `AGENTS.md` 中的 §13.6 命名（`m_` / `s_` / 类方法小驼峰 / Allman 花括号）。
- 临时调试脚本严禁放入 `src/`，统一放根目录 `scratch/`。
- 改动后必须通过 `.\scripts\fight.cmd test`（0 警告、0 错误）。
