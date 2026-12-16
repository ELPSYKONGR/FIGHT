# SaberFlowV2 单人动作试作

[场景入口](SaberFlowV2.tscn) 与[控制器](SaberFlowV2.cs)负责脊柱微弯、连招与锁剑反击的播放、采样与绘制。[Keys](SaberFlowV2.Keys.cs) 定义动作片段，[Rig](SaberFlowV2.Rig.cs) 将姿态求解为身体几何，[Check](SaberFlowV2.Check.cs) 检查几何和连续性。

场景参数 `check` 运行本套断言，`capture <已有目录>` 导出逐帧 PNG。武器绘制复用[公共绘制](../../drawing/README.md)，输出放到 scratch。
