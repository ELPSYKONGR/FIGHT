# FlashManFight V0.1

音乐驱动的双人火柴人对战创作工具。V0.1 仍是 A 阶段立项基线。本分支能播放并导出[《霓虹交锋》双人光剑样片](docs/样片-霓虹交锋.md)，也能把片中的六段单人动作拆开逐帧评审。样片还原旧 demo 实际可见的 1.65 秒，包含砸地、低位格挡和反挥落空。动作是手工编排的，还没有自动导演、可玩战斗或时间轴编辑器。原三标记 ECS 技术探针保留。

**开始单角色评审：** 环境已就绪时，双击根目录的 [workbench.cmd](workbench.cmd)，认准标题中的「正式记录」。建议先看青方「腾空下砸」的 F043 最高点、F057 下劈、F060 落地和 F069 回收。在右栏写帧意见，切动作或重开后可从「已标注帧」跳回。操作、六段范围和记录位置见[单角色评审指南](docs/motion-reviews/README.md)。

## 本地启动（Windows x64）

将仓库放在 **D 盘等非系统本地盘**，使用 64 位 Windows PowerShell 5.1 和系统自带的 `tar.exe`。在仓库根目录运行：

```powershell
.\scripts\fight.cmd setup    # 初次下载、核对哈希、解包；再次运行离线复核
.\scripts\fight.cmd workbench # 单角色动作评审；同根目录 workbench.cmd
.\scripts\fight.cmd duel     # 循环预览双人样片；空格暂停，左右键逐帧，R 重播，B 切换频谱
.\scripts\fight.cmd duel-film # 导出已校验的 MP4 和关键帧图；终端会显示成片路径
```

| 命令（同一入口） | 做什么 |
|---|---|
| `doctor` | 显示工具实际路径、版本、NuGet 缓存、临时目录 |
| `build` | 构建 Debug 宿主及其纯 C# 核心 |
| `test` | ECS、样片几何、评审存储契约、两项立项校验、C# 格式及三个场景；工作台在两个独立进程验证写入和重开，末项 `MOTION_WORKBENCH_OK` |
| `run` | 打开原三标记舞台 M01、M02、M03 |
| `editor` | 用同一环境打开 Godot 工程 |
| `media` | 打开短时 GPU 录制窗口，生成 1 秒 MP4、解码首帧、媒体报告和渲染日志；成功标志 `MEDIA_SMOKE_OK` |
| `duel-film` | 用真实 GPU 渲染 1280×720、60 FPS、99 帧，与预览共用混音；完整解码、检查两处声画标记后报告 `DUEL_FILM_OK` |

只通过上述入口启动，不用管理员权限，不用改全局 PATH，也不要直接双击编辑器或用系统 `dotnet` 构建。安装包在 `.runtime/archives`，工具在 `.runtime/tools`，依赖和临时文件在 `.runtime/cache`、`.runtime/tmp`。Godot 编辑器使用便携 `editor_data`；项目用户目录位于 `.runtime/profile`；构建产物在各项目的 `bin`、`obj` 或 `.godot`。双人样片在 `scratch/neon-duel/<运行时间>/neon-duel.mp4`，三标记录制在 `scratch/media-probe/<运行时间>/`。以上均相对本仓库，均不提交。哈希不符会停止，请按[工具锁定清单](config/toolchain-lock.json)复核归档，勿跳过校验。

## 阅读入口

- [项目立项书](立项/项目立项书.md)说明目标、范围、技术候选及里程碑。
- [文件索引](FILE_INDEX.md)含源码入口、模块依赖图和立项材料导航。
- [当前架构：类与函数](docs/当前架构-类与函数.md)画出单人预览、意见保存、双人出片和 ECS 探针的调用路径。
- [工程开发通用标准](立项/AIrules/工程开发通用标准ENGINEERING_STANDARD_ENHANCED_v2.1.md)以正文 v2.4 为准，§13.6 约束 ECS 类命名与花括号格式。
- [ADR-001：技术栈与 ECS 边界](docs/ADR-001-技术栈与ECS边界.md)记录框架类的写入权、命名、验证结果及进入业务实现的条件。
- [规则包](立项/AIrules/README.md)提供注册表、交互模板、Schema 与验收矩阵。
- [变更记录](CHANGELOG.md)记录设计演进。

## 版本与范围

本次提交版本为 V0.1。既有材料中的 V1.0 表示完整工作台的远期目标，规则包独立使用自身版本号。当前技术路线待审定，游戏概念验证归入 E 扩展阶段。

离线出片需求覆盖横版16:9与竖版9:16、1080p与4K UHD、60/120 FPS。各档当前为待实现、待测试的能力目标。

## 设计期检查

通常运行 `.\scripts\fight.cmd test` 即可。只查立项时，从仓库根目录直接使用 `setup` 已安装的解释器（无需系统 Python 或 pip）：

```powershell
.\.runtime\tools\python\python.exe -I -X utf8 -B 立项/check_docs.py
.\.runtime\tools\python\python.exe -I -X utf8 -B 立项/AIrules/validate_rules.py
```

文档检查使用 Python 标准库；规则检查另需 PyYAML。两项工具的职责和覆盖差异见规则包入口。Schema 与纸面用例还包含后续工具须补齐的语义检查。

标注为“本机”的历史参考路径按原出处留存。未搬迁的资料和未编写的回退模板会产生告警；校验通过不等于规则通过主持人审定。
