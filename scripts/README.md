# 便携工具链

`branch-media` 复用单人场景和媒体校验，生成六种动作分支的半速同屏对照与抽帧图。交互查看用 `solo` 后按 3。

`solo` 和 `solo-media` 分别启动[单人试验场](../src/desktop/experiments/solo-motion/README.md)和导出两条路线。后者用便携 FFmpeg 编码并检查分辨率、帧率和帧数。

`reversal` 和 `reversal-media` 使用相同的投影和编码流程。导出模式在 60 FPS 下依次播放原速和半速，生成六姿态图。

`sparky`、`sparky-media` 经 [sparky.ps1](sparky.ps1) 校验本地原片的 SHA-256，抽取 F1236～1285 后打开同屏场景。导出模式额外编码并核对 500 帧、48 FPS、1600×800。

从仓库根目录运行 `.\scripts\fight.cmd <命令>`。[fight.cmd](fight.cmd) 启动子 PowerShell，[dev.ps1](dev.ps1) 分派 setup、doctor、build、test、run、editor、media。

[setup.ps1](setup.ps1) 按[工具锁](../config/toolchain-lock.json)安装并核对归档。[environment.ps1](environment.ps1) 将工具、用户配置与缓存定位到工程盘。[media-probe.ps1](media-probe.ps1) 执行三标记录样与媒体检查。临时输出放在 scratch，构建、测试与运行均使用便携工具。
