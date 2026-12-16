# 独立动作工作台

从仓库根目录双击 `启动动作工作台.cmd` 打开。FBX 查看器默认使用仓库的 `reference/fbx-library/`，需通过 Git LFS 下载实体素材。

两份转换配方使用 Human Melee 的原模型和动画。可将解包目录放在 `reference/human-melee-free/`，或通过环境变量 `FIGHT_HUMAN_MELEE_FBX_ROOT` 指定。现有相邻 `flashMan` 工作区也可提供这些文件。转换结果写入本目录的 `exports/`。
