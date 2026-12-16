# FlashManFight V0.1

FlashManFight 是火柴人动作短片的本地开发工程。主工程包含 ECS 舞台探针、两套单人光剑试作、音乐驱动的双人编排，以及原始 FBX 与 2D 火柴人同屏对照。通用战斗裁决、自动导演和成片时间轴仍在立项范围内。

当前角色形象以首次 Flow 双人 GIF 的光滑剪影为准。[形象基准和共用提示词](src/desktop/experiments/flow/提示词.md) · [核心问题](docs/核心问题.md)

本地 `reference/01_BV1WV411R7Rk_光剑决斗.mp4` 与 [RedStickman](docs/role-design/RedStickman.md)、[Lightsaber](docs/weapon-design/Lightsaber.md) 保留作光剑试作参考。

## 本地启动（Windows x64）

仓库须位于非系统本地盘，使用 64 位 Windows PowerShell 5.1 和系统自带的 `tar.exe`。在仓库根目录运行：

```powershell
.\scripts\fight.cmd setup
.\scripts\fight.cmd test
.\scripts\fight.cmd run
```

| 命令 | 作用 |
|---|---|
| `setup` | 下载、核对 SHA-256 并解包；再次运行复核已有归档 |
| `doctor` | 显示工具路径、版本、缓存与临时目录 |
| `build` | 构建桌面宿主、核心与空数据层 |
| `test` | ECS 契约、两项立项校验、C# 格式和桌面探针；标志为 `CORE_SMOKE_OK`、`DESKTOP_SMOKE_OK` |
| `run` | 打开 M01、M02、M03 三标记探针 |
| `solo` | 打开[单人基础运动试验场](src/desktop/experiments/solo-motion/README.md)，按 1、2 切换动作顺序 |
| `solo-media` | 导出两条路线的 60 FPS 视频与六姿态图到 scratch |
| `reversal` | 打开[反向启动原片复现](src/desktop/experiments/solo-motion/README.md#反向启动原片复现) |
| `reversal-media` | 导出反向启动复现的原速、半速视频和六姿态图 |
| `sparky` | 打开[单人动作对照](src/desktop/experiments/solo-motion/README.md)，需要本地 `reference/mov/*BV1Ny4y147J2.mp4` |
| `sparky-media` | 导出原片与两套角色比例的同屏视频、逐帧轮廓对比 CSV |
| `editor` | 使用便携环境打开工程，可选择独立试作场景运行 |
| `media` | 三标记 GPU 录制、完整解码与像素检查，标志为 `MEDIA_SMOKE_OK` |

仅通过统一入口构建、测试与启动，不使用系统全局 SDK。归档、工具、缓存和私有用户目录在 `.runtime/`；临时脚本、日志和媒体输出在 `scratch/`；构建产物在项目的 `bin/`、`obj/` 或 `.godot/`，均不提交。不得跳过[工具锁定校验](config/toolchain-lock.json)。

## 独立动作试作

- [SaberFlow](src/desktop/experiments/saber-flow/SaberFlow.tscn)：起剑、步法、直刺、斜劈与防守串接。
- [SaberFlowV2](src/desktop/experiments/saber-flow-v2/SaberFlowV2.tscn)：脊柱微弯、连招与锁剑反击试作。

两者共用公共光剑绘制，保持现有命名空间兼容调用，均未接入 ECS 或战斗裁决。场景参数 `check` 运行现有几何断言；`capture <已存在目录>` 导出逐帧 PNG。

- [双人音乐编排](src/desktop/experiments/duel-choreo/README.md)可切换两份音乐提示表，观察同一动作库如何重新组合。
- [FBX 同屏对照](src/desktop/experiments/motion3d-demo/README.md)显示同一时刻的 3D 模型、2D 骨架与武器。

## 本地动作工作台与搬迁

双击根目录的 `启动动作工作台.cmd` 打开独立工作台。右栏 FBX 查看器默认浏览 `reference/fbx-library/`。转换示例使用 `scratch/motion3d-workbench/recipes/` 中两份配方，各自的 `fbx_root` 指向相邻 flashMan 工程中的 Human Melee 解包目录。搬迁后若能打开查看器却无法转换，先核对配方目录下的模型、武器与动画文件。

工作台工程和素材库分别位于 Git 忽略的 `scratch/` 和 `reference/`。恢复已有工作环境时需要随项目携带它们。C# 同屏场景的素材查找顺序见[场景说明](src/desktop/experiments/motion3d-demo/README.md)。

## 阅读入口

- [文件索引](FILE_INDEX.md)按目录查职责，[架构总览](docs/ARCHITECTURE.md)按数据流查模块，[类与函数](docs/当前架构-类与函数.md)列出调用链。
- [ADR-001](docs/ADR-001-技术栈与ECS边界.md)：技术栈、写入权与历史证据。
- [立项书](立项/项目立项书.md)与[规则包](立项/AIrules/README.md)：产品范围、规则、模板与验收矩阵。
- [工程规范](AGENTS.md)与[变更记录](CHANGELOG.md)。

当前版本为 V0.1；材料中的 V1.0 是远期目标。横竖屏、1080p/4K UHD、60/120 FPS 为待实现、待验证需求。规则校验通过不代表规则获主持人审定；现有校验器对跨主题引用和尚未编写的回退模板仍输出告警。
