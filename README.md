# FlashManFight V0.1

FlashManFight 是火柴人动作短片的本地开发工程，包含动作编排、姿态求解、武器绘制和 3D 动作重定向。通用战斗裁决、自动导演和成片时间轴仍在立项范围内。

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
| `test` | 核心契约、立项校验、构建、C# 格式、桌面探针和场景检查 |
| `run` | 打开 M01、M02、M03 三标记探针 |
| `editor` | 使用便携环境打开工程 |
| `media` | 三标记 GPU 录制、完整解码与像素检查，标志为 `MEDIA_SMOKE_OK` |

仅通过统一入口构建、测试与启动，不使用系统全局 SDK。不得跳过[工具锁定校验](config/toolchain-lock.json)。工具及缓存保存在 `.runtime/`，构建产物放在项目的 `bin/`、`obj/` 或 `.godot/`，均不提交。`scratch/` 默认由 Git 忽略，仅指定的归档原片、历史记录和分析脚本随仓库保存。

独立场景及操作说明见[场景目录](src/desktop/experiments/README.md)，命令参数见[脚本说明](scripts/README.md)。

## 本地动作工作台与搬迁

双击根目录的 `启动动作工作台.cmd` 打开 [独立工作台](tools/motion3d-workbench/README.md)。右栏 FBX 查看器默认浏览 `reference/fbx-library/`。

`reference/` 随仓库分发。视频与 FBX 通过 Git LFS 下载，已有检出可执行 `git lfs pull` 取得素材。C# 同屏场景的素材查找顺序见[场景说明](src/desktop/experiments/motion3d-demo/README.md)。

## 阅读入口

- [文件索引](FILE_INDEX.md)按目录查职责，[架构总览](docs/ARCHITECTURE.md)按数据流查模块，[类与函数](docs/当前架构-类与函数.md)列出调用链。
- [ADR-001](docs/ADR-001-技术栈与ECS边界.md)：技术栈、写入权与历史证据。
- [立项书](立项/项目立项书.md)与[规则包](立项/AIrules/README.md)：产品范围、规则、模板与验收矩阵。
- [工程规范](AGENTS.md)与[变更记录](CHANGELOG.md)。

当前版本为 V0.1；材料中的 V1.0 是远期目标。横竖屏、1080p/4K UHD、60/120 FPS 为待实现、待验证需求。规则校验通过不代表规则获主持人审定；现有校验器对跨主题引用和尚未编写的回退模板仍输出告警。
