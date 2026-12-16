# FlashManFight FBX 素材库

本库集中存放从 `G:\FBX素材` 选出的首批动作源和剑术参考。原始目录保留。先打开动作工作台，点 **打开 FBX 查看器… → 打开 FBX…**，文件对话框会定位到本目录。加载文件后，在上方选择片段，底部可以播放、暂停或拖进度。左键旋转、右键平移、滚轮缩放。纯骨架文件自动显示骨架。

## 首批动作建议

| 优先用途 | FBX | 先看片段 |
|---|---|---|
| 双手共握攻击与待机 | `01_优先动作/KayKit/Rig_Medium_CombatMelee.fbx` | `Melee_2H_Idle`、`Melee_2H_Attack_Chop`、`Melee_2H_Attack_Slice`、`Melee_2H_Attack_Stab`。旋身斩适合第二轮，先核对侧视轮廓 |
| 基础步法与衔接 | KayKit 的 `Rig_Medium_MovementBasic.fbx` 和 `Rig_Medium_MovementAdvanced.fbx` | `Walking_A`、`Running_A`、`Walking_Backwards`、`Dodge_Backward`、`Dodge_Forward`。跳跃可以从 `Jump_Start`、`Jump_Idle`、`Jump_Land` 分段观察 |
| 受击、倒地 | KayKit 的 `Rig_Medium_General.fbx`，Quaternius 的 `UAL1_Standard.fbx`、`UAL2_Standard.fbx` | `Hit_A`、`Hit_B`、`Hit_Chest`、`Hit_Head`、`Hit_Knockback`。用 `LayToIdle` 看起身 |
| 剑招分段参考 | `01_优先动作/Quaternius_UPL2/UAL2_Standard.fbx` | `Sword_Regular_A` 与 `Sword_Regular_A_Rec`、`Sword_Regular_B` 与 `Sword_Regular_B_Rec`。用 `Sword_Regular_Combo` 看连续编排，用 `Sword_Block`、`Sword_Dash` 看互相衔接。进双手链前核对实际握法 |
| 真人剑术参考 | `02_剑术参考_CMU/02_07.fbx`、`02_08.fbx`、`02_09.fbx` | CMU 元数据标为 swordplay。已检出 43 骨骼的纯骨架动作，时长约 18.76、12.50、8.61 秒。供观察站位、发力和恢复 |

**接入限制**：KayKit 使用 `hips / upperarm.l / lowerarm.l` 等骨名，Quaternius 使用 `pelvis / upperarm_l / lowerarm_l` 等骨名，CMU 使用自身的髋部骨架。它们和工程现用 Human Melee 配方的命名及绑定不同。查看器可直接选片播放。要导出项目用火柴人动作，仍需做对应骨骼映射、武器抓点和脚尖同向检查，再确定前摇、有效段、恢复段与取消窗口。新版 KayKit 四包共有 61 个片段，两份 Quaternius 原地包共有 86 个片段。整包复制以保留内部动画片段，CSV 标记了看片优先级。

## 其他来源和暂缓原因

| 素材 | 处理理由 |
|---|---|
| Quaternius `_RM` 版 | 对应原地版有同一批片段。保留源文件，可按需取根位移曲线 |
| KayKit 其它新版包 | 大体型近战可作补充，动作体型与首批 Rig_Medium 不同。远程、生活、变形、持弓持枪的动作超出本轮范围 |
| KayKit 旧版 | 31 个 FBX 检出动作，3 个无动画。部分动作用旧式低关节骨架，例如 `AttackCombo` 的骨架仅有 6 骨。保留作节奏参考 |
| 其余 CMU | 2,540 个按文件元数据索引，按需挑选。与现有武器动作的关联度、纯骨架的抓点及重定向仍需逐条确认。CMU 官方允许随商用品使用，原始素材及转换版涉及单独出售限制，保留署名与来源。 [CMU 原站](https://mocap.cs.cmu.edu/) |
| Ubisoft LAFAN1 | 85 个全保留在原目录供研究。上游采用 CC BY-NC-ND 4.0，涉及商业用途或传播改作时按上游许可判断。 [Ubisoft 数据仓库](https://github.com/ubisoft/ubisoft-laforge-animation-dataset) · [本地 resolved 版的上游](https://github.com/orangeduck/lafan1-resolved) |
| Mesh2Motion、Mixamo、Bandai Namco | 本地分别是 Blend/glTF/BVH 资产、下载说明、BVH 动捕数据，均无 FBX。Bandai Namco 两套数据另外采用 CC BY-NC 4.0。 [Bandai Namco 数据条款](https://github.com/BandaiNamcoResearchInc/Bandai-Namco-Research-Motiondataset) |

KayKit 与 Quaternius 的发布页标注 CC0。副本旁保留了作者的许可证。 [KayKit 新版](https://kaylousberg.itch.io/kaykit-character-animations) · [KayKit 旧版](https://kaylousberg.itch.io/kaykit-animations) · [Quaternius UAL1](https://quaternius.com/packs/universalanimationlibrary.html) · [Quaternius UAL2](https://quaternius.com/packs/universalanimationlibrary2.html)

## 核对记录

- [FBX 总索引](FBX总索引.csv)覆盖 2,683 个原始 FBX。实际导入 125 个，其中 Quaternius 与新旧 KayKit 55 个全部扫描，另外抽查 CMU 63 个、LAFAN1 7 个。其余按原索引或描述归类。
- [动画片段索引](动画片段索引.csv)列出已复制的 150 个片段，含时长、轨道数与建议。
- [已整理文件校验](已整理文件校验.csv)记录 10 个 FBX 副本的来源与 SHA-256。副本含 6 个优先包、3 个剑术参考及 1 个静态配套模型。
