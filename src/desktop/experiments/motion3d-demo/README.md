# FBX 与火柴人同屏对照

[主场景](Motion3DDemoScene.tscn) 左侧显示 FBX 模型，右侧显示相同时间点的 2D 姿态。[Motion3DFbx](Motion3DFbx.cs) 加载资产并采样骨骼，[场景控制器](Motion3DDemoScene.cs) 调用[核心重定向](../../../core/Motion3D/README.md)，[绘制代码](Motion3DDemoScene.Drawing.cs) 处理角色外观。

移动项目后，可用场景参数 `--fbx-root <目录>` 指定 Human Melee 解包根目录，也可设置 `FLASHMAN_FBX_ROOT`。参数优先，其次是环境变量，最后才查找相邻 flashMan 工程。独立工作台的 JSON 配方另行保存素材路径。
