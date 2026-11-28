# 基础动作 · r1

地面动作、角色右手单持 Lightsaber，移动和攻击独立输入。沿用 [RedStickman](../../role-design/RedStickman/README.md) 与 [Lightsaber](../../weapon-design/Lightsaber/README.md) 定稿；成片不显示骨骼关节。解剖左右不随镜头或朝向改变。部分角度的剑身投影缩短用于表现纵深，不改变剑本体比例。

- [移动](move/README.md)：前进踏步、跑步、后撤、原地转身，另有跑步接横斩样片。
- [攻击](attack/README.md)：横斩、反斩、上挑、下劈，以及快、重两条连段。

## 三个交接姿态

| 姿态 | 动作交接 |
| --- | --- |
| 预备位 | 左脚在前、右脚在后，右手把剑置在身体右前。所有移动的落稳帧可以接横斩；转身后用新朝向的预备位。 |
| 左侧位 | 横斩第 17 帧，两脚不换位，重心偏前，右手把剑带到左侧腰高。反斩和上挑共用该姿态和入段剑轴速度；正侧面的 2D 投影仍在身体前缘。 |
| 高位 | 上挑第 18 帧，双脚不动，右手和剑在头侧上方。下劈直接从该帧起动，不回预备位。 |

交接帧不重复播放。横斩只吃一次分支输入：没有续按就走本招回位；上挑单独打完也有自己的回位。样片演示打空后照样能接；当前只有动画和输入状态，没有目标、伤害、格挡、浮空、无敌帧或受击硬直。

## 试玩与重导

在仓库根目录运行：

```powershell
.\scripts\basic-motion.ps1 preview
.\scripts\basic-motion.ps1 check
.\scripts\basic-motion.ps1 export
```

试玩按键：`D` 前进、`Shift+D` 跑、`A` 后撤、`Q` 原地转身。左右方向以当前朝向为准；`J` 横斩，横斩过程中再按 `J` 接反斩、按 `K` 接上挑。上挑过程中再按 `K` 接下劈。移动中按 `J` 会记下横斩，在落稳时执行；跑步时先刹停。

这是独立 [Godot 审查场景](../../../src/desktop/samples/basic-motion/BasicMotion.tscn)，没有改主场景。原速 MP4 为 60 FPS；半速 GIF 保留了动作的逐帧顺序。导出脚本也会把原始 PNG 序列写入 `scratch/basic-motion` 下的当次导出目录。
