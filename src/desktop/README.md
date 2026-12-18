# 桌面宿主

[project.godot](project.godot) 默认加载 [ProbeScene.tscn](ProbeScene.tscn)。[ProbeScene](ProbeScene.cs) 装配三标记夹具，[StageView](StageView.cs) 消费核心快照并绘制。

[独立场景](experiments/README.md) 按功能组织动作预览和对照入口。[公共绘制](drawing/README.md) 负责武器外形与残影。桌面项目引用核心层与数据层，表现节点只读取快照或姿态。
