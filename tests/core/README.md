# 核心契约测试

[动作状态机测试](ActionFlowTests.cs) 检查非法输入、释放与完成、取消、受扰、失衡、延迟改意图和收势。对六段单人预览每四分之一帧检查支撑、脚滑、腿长、位移与分岔前一致性。

[单人运动测试](SoloMotionTests.cs) 由 ECSWorld.test.cs 调用，核对两条徒手路线、三维骨长、接缝速度、触地、转身、腾空轨迹和闭环。

[单人原片对照测试](SparkyStudyTests.cs) 使用两套尺寸按四分之一帧采样，核对四肢骨长、支撑顺序、脚底锁定、穿地与关节位移。像素对比由 `sparky-media` 在有原片时独立执行。

[反向启动复现测试](ReversalMotionTests.cs) 按四分之一帧检查脚底与脚尖锁定、四肢骨长，以及站高、头肩先行和反向落脚的顺序。

[测试项目](FlashManFight.Core.Smoke.csproj) 只引用核心项目。[ECSWorld.test.cs](ECSWorld.test.cs) 检查实体、排序和快照隔离，并调用[双人编排测试](DuelChoreographerTests.cs)与[骨骼重定向测试](Motion3DTests.cs)。

从仓库根目录运行 `.\scripts\fight.cmd test`。核心成功标志为 `CORE_SMOKE_OK`，后续还会运行立项校验、桌面构建、格式检查和三标记探针。场景采帧和视觉验收单独执行。
