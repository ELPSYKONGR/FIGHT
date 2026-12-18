# 便携工具链

从仓库根目录运行 `.\scripts\fight.cmd <命令>`。[fight.cmd](fight.cmd) 启动子 PowerShell，[dev.ps1](dev.ps1) 分派命令。基本命令见[启动说明](../README.md)。

[setup.ps1](setup.ps1) 按[工具锁](../config/toolchain-lock.json)安装并核对归档。[environment.ps1](environment.ps1) 将工具、用户配置与缓存定位到工程盘。[media-probe.ps1](media-probe.ps1) 执行三标记录样与媒体检查。

## 动作预览与导出

| 预览 | 导出 | 功能 |
|---|---|---|
| `solo` | `solo-media` | 单人运动路线 |
| `solo` 后按 3 | `branch-media` | 动作分支同屏对照 |
| `reversal` | `reversal-media` | 反向启动 |
| `sparky` | `sparky-media` | [校验片源并抽帧](sparky.ps1)，对照姿态重建 |

操作与输入要求见[单人场景](../src/desktop/experiments/solo-motion/README.md)。导出通过便携 FFmpeg 编码并检查分辨率、帧率和帧数，输出放在 `scratch/`。
