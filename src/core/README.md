# 核心层

[FlashManFight.Core.csproj](FlashManFight.Core.csproj) 编译四个纯 C# 模块，各自的输入与输出如下。

| 模块 | 输入 | 输出 |
|---|---|---|
| [ECS](ECS/README.md) | 实体 ID、舞台坐标 | 有序只读快照 |
| [单人运动](Solo/README.md) | 基础动作顺序、采样时刻 | 21 点三维姿态与估计重心 |
| [双人编排](Duel/README.md) | 音乐提示、动作块 | 编排时间表与双人姿态 |
| [3D 重定向](Motion3D/README.md) | 骨骼采样、投影参数、资产线索 | 2D 骨架与武器判断 |

桌面表现和[契约测试](../../tests/core/README.md)使用这些结果。FBX 文件读取和 Godot 节点生命周期由桌面层负责。
