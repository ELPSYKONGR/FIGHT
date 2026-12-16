# FlashManFight 架构总览

桌面工程使用 Godot .NET。核心、数据与桌面的依赖方向由 [ADR-001](ADR-001-技术栈与ECS边界.md) 约束。当前有四条独立运行的数据流。

| 入口 | 输入、处理和输出 | 子系统说明 |
|---|---|---|
| 单人基础运动 | 顺序约束和转身入口匹配生成轨道，三维姿态求解后由桌面正交绘制 | [核心](../src/core/Solo/README.md) · [试验场](../src/desktop/experiments/solo-motion/README.md) |
| 默认三标记探针 | ProbeScene 建立实体和位置，StageSnapshotSystem 复制并排序快照，StageView 只读绘制 | [ECS](../src/core/ECS/README.md) |
| 双人音乐编排 | 音乐提示表和双人动作块组成时间表，按帧取样得到双方姿态，桌面场景绘制并可采帧、生成音轨 | [编排核心](../src/core/Duel/README.md) · [双人场景](../src/desktop/experiments/duel-choreo/README.md) |
| FBX 同屏对比 | 桌面端加载 FBX 并取骨骼，核心投影为 2D 姿态并分析武器，场景在同一时间点绘制模型与火柴人 | [重定向核心](../src/core/Motion3D/README.md) · [同屏场景](../src/desktop/experiments/motion3d-demo/README.md) |

[两套单人光剑试作](../src/desktop/experiments/README.md) 直接对各自的关键帧取样。[数据层](../src/data/README.md) 预留持久化边界。独立动作工作台是 tools/motion3d-workbench 下的另一个 Godot 工程，有自己的 GDScript 转换与预览流程。

逐函数调用见[当前架构](当前架构-类与函数.md)。规则草案及验收条件见[立项入口](../立项/README.md)，构建、验证与缓存位置见[工具链](../scripts/README.md)。
