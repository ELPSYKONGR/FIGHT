# tests/ — 契约与回归测试目录说明

> 上级总索引：[FILE_INDEX.md](../FILE_INDEX.md)

## 目录职责
存放核心无引擎契约测试、桌面宿主回归测试与媒体校验测试，保障修改核心或渲染逻辑时不引入回归。

## 子目录清单

| 子目录 | 职责 | 说明 |
|---|---|---|
| `core/` | 纯 C# 核心契约测试（ECS、双人物理守恒、跨歌曲重排） | 仅引用 `src/core/`，无 Godot 运行时依赖；通过标志 `CORE_SMOKE_OK` |
| `desktop/` | 桌面端场景与持久化行为回归测试 | 验证工作台与场景入口启动及状态读写 |
| `media/` | 媒体录制、完整解码与像素/轮廓检查脚本 | 配合 `scripts/media-probe.ps1` 验证出片质量；通过标志 `MEDIA_SMOKE_OK` |

## 执行与隔离约束
- 统一通过 `.\scripts\fight.cmd test` 运行全工程门禁，不直接调用系统全局 `dotnet` / `godot`。
- 测试产生的临时文件与输出必须使用隔离目录或 `scratch/`，严禁覆盖 `docs/motion-reviews/` 下的正式意见。
