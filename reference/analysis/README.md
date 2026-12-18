# FlashManFight 参考资料分析 1.0

| 参考来源 | 分析成果 | 主要学习内容 |
|---|---|---|
| [原始视频](../mov/) | [mov-output](mov-output/) | 画面与声音证据、动作时序、交互、重建与复核 |
| [文字参考](../text-description/) | [单篇笔记](text-output/README.md) · [四库交手研究](text-output/四库交手研究.md) · [文字分析索引](text-output/文字分析索引.xlsx) | 措辞、动作意图、剧本和改写，区分原意、推断与创作选择 |

两类参考共用 [learn.md](learn.md)、[审美宪章](审美宪章.md)、[规则卡模板](规则卡模板.md)、动作规律和剧本笔记。原始材料和已确认的人工标注保持原样。临时测量与试筛选放在 `scratch/analysis/`。

## 顶层基准与验证入口

- [视频版需求](../../docs/视频版需求-1.2.md) · [游戏版需求](../../docs/游戏版需求-1.2.md) · [路线图](../../docs/路线图-1.2.md)。当前以视频版验收，创作与研究并行。
- [审美宪章](审美宪章.md) · 标杆作品、反感清单与主持人 10 秒 A/B 偏好日志（最高审美输入）。
- [规则卡模板与失败案例库](规则卡模板.md) · 跨会话、跨模型通用的规则卡结构、风格标签与定期蒸馏办法。
- [首轮实验与回归考题](首轮实验与回归考题.md) · 六视角核对表、首轮三大最小闭环实验与 5 道固定原创考题。

## 视频分析记录

- [研究所逐片记录](mov-output/研究所记录.md) · [全库逐路径校验](mov-output/全库核对.tsv) · [短枪专题](动作规律/短枪.md) · [线端重物](动作规律/线端重物.md) · [弓箭](动作规律/弓箭.md) · [重型枪械](动作规律/重型枪械.md)。区分全片测量和逐片精读，附六视角、提示词及旧规则复查。

- [从原片到原创视频](learn.md#从原片到原创视频) · [代码控制与提示词控制](learn.md#同一个动作怎样走两条路径)。分析新素材前先读 `learn.md`，完成后按证据修订。
- [剧本与交互创作笔记](剧本与交互.md) · [交付前查漏](视频分析流程大纲-1.0.md#交付前查漏) · [下一部片怎样选](视频分析流程大纲-1.0.md#下一部片怎样选)
- [视频分析索引](mov-output/视频分析索引.xlsx) 按视频 ID 维护原片、结果目录、时间分段、单人动作和复核记录。原片和结果目录相对仓库根目录。 新增的「六视角」和「剧本与画面」两页覆盖 全部 34 份档案。首片两页内容从下方原笔记整理。
- VID-0001 阿尔法 vs 伞 · [动作描述与提示词](mov-output/01_阿尔法vs伞_BV1JZ4y1G742/动作描述与提示词.md) · [全片解析](mov-output/01_阿尔法vs伞_BV1JZ4y1G742/analysis_summary.md) · [重建与声音对照](mov-output/01_阿尔法vs伞_BV1JZ4y1G742/review.html) · [原画逐帧查看](mov-output/01_阿尔法vs伞_BV1JZ4y1G742/index.html) · [标准骨架试算](mov-output/01_阿尔法vs伞_BV1JZ4y1G742/rig_comparison.png)
  - [剧本与交互拆解](mov-output/01_阿尔法vs伞_BV1JZ4y1G742/剧本与交互拆解.md) · [循环看反扑](mov-output/01_阿尔法vs伞_BV1JZ4y1G742/review.html#story=2) · [循环看相持](mov-output/01_阿尔法vs伞_BV1JZ4y1G742/review.html#story=3) · [原创习作](mov-output/01_阿尔法vs伞_BV1JZ4y1G742/剧本与交互拆解.md#最后一响)

## 文档入口

- [身体通用](动作规律/身体通用.md) · [持械共性](动作规律/持械共性.md) · [长刃](动作规律/长刃.md) · [伞](动作规律/伞.md) · [棍棒](动作规律/棍棒.md) · [锤](动作规律/锤.md) · [鞭](动作规律/鞭.md) · [弓箭](动作规律/弓箭.md) · [重型枪械](动作规律/重型枪械.md)。各武器页分开维护身体适配和器物动作。
- [分析规则 1.0](分析规则-1.0.md) 定义分析对象、证据等级、数据边界和验收门槛。
- [分析流程大纲 1.0](视频分析流程大纲-1.0.md) 定义从视频进入到候选动作和复核结果的顺序。
- [工具说明 1.0](工具说明-1.0.md) 固定本地工具、入口命令、输出位置和工具职责。

## 当前试筛选入口

从仓库根目录运行：

```powershell
pwsh -NoLogo -NoProfile -ExecutionPolicy Bypass -File scripts\setup.ps1
pwsh -NoLogo -NoProfile -ExecutionPolicy Bypass -File scripts\dev.ps1 test
pwsh -NoLogo -NoProfile -ExecutionPolicy Bypass -File reference\mov_analysis\run_analysis.ps1 scan
```

已有视频库的扫描结果位于 `reference/mov_analysis/video_metrics.json`。新的试筛选结果放在 `scratch/analysis/<批次>/`，按批次保存工具版本、输入哈希、参数和人工复核结论。
