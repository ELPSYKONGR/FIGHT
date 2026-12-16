# SaberFlow 单人动作试作

[场景入口](SaberFlow.tscn) 与[控制器](SaberFlow.cs)负责起剑、步法、直刺、斜劈与防守的播放、采样与绘制。[Keys](SaberFlow.Keys.cs) 定义动作片段，[Rig](SaberFlow.Rig.cs) 将姿态求解为身体几何，[Check](SaberFlow.Check.cs) 检查几何和连续性。

场景参数 `check` 运行本套断言，`capture <已有目录>` 导出逐帧 PNG。武器绘制复用[公共绘制](../../drawing/README.md)，输出放到 scratch。
