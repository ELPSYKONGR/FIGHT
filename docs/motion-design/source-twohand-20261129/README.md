# RedStickman + Lightsaber：双手源动作适配

日期：2026-11-29。范围：单人、真实FBX动作驱动的双手持剑试作，不改既有单手基础动作和双人样片。

## 已确认依据

用户指定[RedStickman](../../role-design/RedStickman/README.md)和[Lightsaber](../../weapon-design/Lightsaber/README.md)作为当前外观依据，并明确保留双手共握。图中右手单持是已有示例，不据此撤销双手要求。两份设计固定外观与表现，不将其中内容扩大解释为碰撞、战斗时序或软件权限指令。

- 角色为不透明`#DC1100`；实心圆头，固定头径D=57.2；躯干.25D、手臂.20D、腿.21D、脚掌厚.22D。
- 光剑完全复用`ReferenceSaberDrawing`，柄长.91D、亮刃1.81D、总长2.72D；白芯`#FFFFFF`、光晕`#FF1B05`。
- 双手整体前移：后手位于原设计距柄尾.29D的参考握点，前手位于.51D，两手相距.22D；原单手定稿及剑柄/亮刃尺寸不变。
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


## 2026-11-29 用户反馈修正

- 双脚的初始外展方向由源姿态中两脚的站位决定，此后仍按解剖L/R身份保存；不再把L/R直接当成屏幕左右而将脚尖画反。
- 两臂根部投影到实际绘制的躯干曲线上，复用同一组曲线点，保证肩臂连续；源肩宽不再产生悬空臂根。
- 双握点前移到柄尾起.29D和.51D，不通过缩短光剑或放大手部补握位。
- 新增实际历史握点/剑尖组成的拖尾面片，包含握点平移；旧扇面只按当前握点和角差绘制，不再用于此场景。静态剑光和原单手场景的接口不变。
- 新增`tests/media/check-source-silhouette.py`：逐张读取97帧PNG，检查定稿不透明红色区域只有一个主要连通块。旧片复现1帧轮廓分离，修正版97帧全部通过。避免把光剑红光误当成角色像素。
- 导出增加Godot错误日志门槛：即使进程成功退出，只要渲染日志有ERROR/EXCEPTION也不发布MP4。
- 尺寸图`dimensions.png`显示D=57.2px，柄长52.05px、亮刃103.53px、全长155.58px；两手前移不改变这些尺寸。
- 最新输出：`scratch/source-motion/d0551811e796406d915143dccb57acda/`。已看F000/F036/F064和尺寸图；构建0警告0错误，修改文件格式、核心契约、旧双人场景启动通过，4段视频解码及帧数检查通过。
- 全工程检查的旧文档/旧格式阻断仍保留，未修改用户文件。
