# RedStickman + Lightsaber：双手源动作适配

日期：2026-11-29。范围：单人、真实FBX动作驱动的双手持剑试作，不改既有单手基础动作和双人样片。

## 已确认依据

用户指定[RedStickman](../../role-design/RedStickman/README.md)和[Lightsaber](../../weapon-design/Lightsaber/README.md)作为当前外观依据，并明确保留双手共握。图中右手单持是已有示例，不据此撤销双手要求。两份设计固定外观与表现，不将其中内容扩大解释为碰撞、战斗时序或软件权限指令。

- 角色为不透明`#DC1100`；实心圆头，固定头径D=57.2；躯干.25D、手臂.20D、腿.21D、脚掌厚.22D。
- 光剑完全复用`ReferenceSaberDrawing`，柄长.91D、亮刃1.81D、总长2.72D；白芯`#FFFFFF`、光晕`#FF1B05`。
- 右手仍是原设计握点，距柄尾.29D；副手固定在右手后方.22D处（距柄尾.07D），这是本次双手适配新增的试作握位，未修改原单手定稿。
- 双手端点按剑轴对位，剑柄先画、手臂后画，手覆盖握持处；轮廓不用骨骼线、节点圆块、灰色远侧肢体或描边。
- 3D源运动提供骨架运动趋势，投影后固定头径与肢体粗细；剑轴取作者右手Prop骨骼的侧视方向，再使用固定二维剑长，不拉伸光剑。
- 接地以脚底为准；逐帧从源脚趾高度识别接地段，接地段锁定水平位置，不将“源文件能播放”视为脚步已经合格。

## 当前代码

`SourceMotionStudy`是新的独立Godot场景，复用既有光剑画法。输入采用已下载Attack2H01的骨架采样数据（1–49源帧、30fps、半源帧求值后97个姿态），没有手写关键姿态冒充原始动作。使用原骨架的解剖L/R身份，副手跟随独立握位；未引入换手。

- `src/desktop/samples/source-motion/SourceMotionStudy.cs`：样片读取、侧视适配、双握点、接地、播放和采帧。
- `src/desktop/samples/source-motion/SourceMotionStudy.tscn`：独立入口。
- `scripts/source-motion.ps1`：构建、约束检查、预览、完整/前摇/攻击/后摇导出及完整解码。

```powershell
# Source必须是工程内的本地采样文件，素材不进入Git。
.\scripts\source-motion.ps1 check -Source "$PWD\scratch\source-motion-input\attack2h01.json"
.\scripts\source-motion.ps1 preview -Source "$PWD\scratch\source-motion-input\attack2h01.json"
.\scripts\source-motion.ps1 export -Source "$PWD\scratch\source-motion-input\attack2h01.json"
```

空格暂停/继续，左右键逐帧。输出位于`scratch/source-motion/<独立运行ID>/`，不会覆盖既有动作意见或成片。准备0–30、挥击30–44、恢复44–96为输出60fps下的右开区间；完整96帧，另采末端姿态供检查。分段只用于参考片，不宣称实装攻击判定、命中、取消或连招。

本地采样来自Kevin Iglesias免费Godot/Unreal包的`HumanM@Attack2H01.fbx`，源文件SHA-256在采样JSON中。当前数据已复制到本工程`scratch/source-motion-input/`，运行不依赖另一个工程路径。原始动作及提取数据仅本地使用，不作为独立素材对外再分发；尚未向视频生成服务上传。

## 验收边界

先看固定角色/武器的真实Godot画面，再检查原色、圆角连续性、两手连接、足底与剑刃路线。接地阈值、肢体在侧视中的重叠和副手位置属于试作参数，需要实际画面验收。新场景检查不替代原有完整工程测试。


## 本次核验结果

- 新场景构建0警告0错误；97个姿态的双握点、有限数值和亮刃避头检查通过。定稿圆头较源角色更大，适配时在必要帧联合平移双握点，保持剑轴方向和固定剑长，避免直接套源数据导致穿头。
- 查看实际Godot采帧F000、F007、F020、F036、F064，核对纯红实心轮廓、手柄连接和足底。
- 完整及三段H.264视频通过完整解码，768×448/60fps；分别96、30、14、52帧。当前是动作检查尺寸，不宣称1080p成片。
- 核心契约、结构化规则包、ECS桌面探针、原双人场景启动、工作台独立写入与重开均通过。新增C#文件的格式检查通过。
- 完整`fight.cmd test`未通过：原有未跟踪文件`立项/评审备忘_动作组合与音乐驱动_20261128.md`第1、3行触发禁用词；全工程格式检查另发现原有`BasicMotion.cs`、`BasicMotion.Poses.cs`、`BasicMotion.Check.cs`的格式问题。未修改这些文件，也没有将全套检查报告为通过。
- 输出路径：`scratch/source-motion/c462237a64704632959bdfd446af51f6/`。核验元数据在该目录`verification.json`。
