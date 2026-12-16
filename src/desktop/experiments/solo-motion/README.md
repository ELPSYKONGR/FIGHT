# 单人基础运动试验场

从仓库根目录运行 `.\scripts\fight.cmd solo` 打开 [SoloMotionScene](SoloMotionScene.tscn)。[场景控制器](SoloMotionScene.cs) 将[三维姿态](../../../core/Solo/README.md)正交投影成红色剪影。底部时间轴显示当前单程，可点击定位。

| 操作 | 作用 |
|---|---|
| 1 | 移动 → 下沉 → 起跳 → 落地 → 转身 → 恢复 |
| 2 | 移动 → 下沉 → 转身 → 恢复 → 下沉 → 起跳 → 落地 → 恢复 |
| 3 | 同屏播放六个起跳分支，再按一次从头播放。1、2 返回原路线 |
| 空格、左右方向键 | 暂停或继续、逐帧 |
| S | 原速与半速 |
| B | 白色关节点、蓝色估计重心及其最近 42 帧的轨迹 |
| C | 开关腾空重心校正，关闭时只看未校正的内部运动 |

分支视图按 [状态记录](../../../core/Solo/README.md) 回放预设事件，支持暂停、逐帧、半速、点击时间轴与 B 键关节点。此视图始终校正腾空轨迹。运行 `.\scripts\fight.cmd branch-media` 在 `scratch/solo-motion/branches/<时间戳>/` 导出半速六格视频 `branches.mp4`。帧号按原动作 60 Hz 显示。

运行 `.\scripts\fight.cmd solo-media` 会在 `scratch/solo-motion/<时间戳>/` 导出逐帧 PNG、六姿态图 `grid.png` 和 1280×720、60 FPS 的无声 `solo.mp4`。路线 A 和 B 各往返一次，去程看纯色轮廓，返程看关节点与重心。

## 反向启动原片复现

从仓库根目录运行 `.\scripts\fight.cmd reversal`，在固定镜头下查看《武器大师》原版 F530～543 的收步、站高、头肩换向、蹬离和反向落脚。空格暂停，方向键逐帧，S 切换半速，B 查看关节、估计重心和支撑脚，点击时间轴可定位。

`.\scripts\fight.cmd reversal-media` 导出无声 `reversal.mp4` 和六姿态图到 `scratch/solo-motion/reversal/<时间戳>/`。视频先原速再半速，两遍之间切回起始位置。

## 单人原片对照

运行 `.\scripts\fight.cmd sparky` 打开 [SparkyStudyScene](SparkyStudyScene.tscn)。请保留本地 `reference/mov/*BV1Ny4y147J2.mp4` 原文件。按文件实际 48 FPS 取 F1236～1285，左侧是原片裁框，右侧是同镜头下的实时重建。地面短刻度跟随摄影机，青色横线标出支撑脚。首尾回放处会切回起始姿态。

| 操作 | 作用 |
|---|---|
| 空格、左右方向键、点击时间轴 | 播放或暂停、逐帧、定位 |
| S | 原速与四分之一速 |
| R | 参考估算比例与项目比例 |
| B | 关节点和估计重心 |
| V | 在重建画面下叠加原片 |

运行 `.\scripts\fight.cmd sparky-media` 导出至 `scratch/solo-motion/sparky/<时间戳>/`。无声视频 `compare.mp4` 先展示估算比例，再展示项目比例，每种都播放原速与四分之一速。慢放左侧重复源帧，右侧每四分之一帧重新求解。

`comparison.csv` 分两组记录原速各 50 帧的横移、脚高、髋与头相对标注的修正量（像素），以及两侧角色色块的交集、面积和交并比（IoU）。色块受压缩、遮挡、线宽和体型影响，分数只能衡量画面重合程度。
