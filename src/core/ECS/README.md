# 舞台实体与快照

[EntityID](EntityID.cs) 标识实体，[StagePositionComponent](StagePositionComponent.cs) 保存世界坐标。[ECSWorld](ECSWorld.cs) 负责登记实体、更新位置，重复登记或写入未知实体会失败。

[StageSnapshotSystem.capture](StageSnapshotSystem.cs) 只收集已设置位置的实体，按 ID 排序后复制为只读快照。[StageView](../../desktop/StageView.cs) 持有快照，之后的世界更新不会改变旧快照。
