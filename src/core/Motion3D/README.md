# 3D 动作重定向

[Motion3DClip](Motion3DClip.cs) 表示可按时间取样的骨骼动作。[Motion3DRetarget.sample](Motion3DRetarget.cs) 接受动作片段或骨骼取样函数，将指定时刻的姿态按视角与镜像参数投影为 2D 骨架。

[Motion3DWeaponAnalyzer](Motion3DWeaponAnalyzer.cs) 根据握持运动和资产线索判断武器与特效策略。[同屏场景](../../desktop/experiments/motion3d-demo/README.md) 负责 FBX 读取和绘制。
