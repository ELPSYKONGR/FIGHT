# FlashManFight 视频分析 1.0

本目录保存可复用的视频分析规则、流程和工具环境说明。临时测量与试筛选放在 `scratch/analysis/`，本批分析结果保存到 [output](output/)。原始视频、原始音频和已经确认的人工标注不在分析脚本中覆盖。

## 视频分析记录

- [从原片到原创视频](learn.md#从原片到原创视频) · [代码控制与提示词控制](learn.md#同一个动作怎样走两条路径)。分析新素材前先读 `learn.md`，完成后按证据修订。
- [剧本与交互创作笔记](剧本与交互.md) · [交付前查漏](视频分析流程大纲-1.0.md#交付前查漏) · [下一部片怎样选](视频分析流程大纲-1.0.md#下一部片怎样选)
- [视频分析索引](output/视频分析索引.xlsx) 按视频 ID 维护原片、结果目录、时间分段、单人动作和复核记录。原片和结果目录相对仓库根目录。
- VID-0001 阿尔法 vs 伞 · [动作描述与提示词](output/01_阿尔法vs伞_BV1JZ4y1G742/动作描述与提示词.md) · [全片解析](output/01_阿尔法vs伞_BV1JZ4y1G742/analysis_summary.md) · [重建与声音对照](output/01_阿尔法vs伞_BV1JZ4y1G742/review.html) · [原画逐帧查看](output/01_阿尔法vs伞_BV1JZ4y1G742/index.html) · [标准骨架试算](output/01_阿尔法vs伞_BV1JZ4y1G742/rig_comparison.png)
  - [剧本与交互拆解](output/01_阿尔法vs伞_BV1JZ4y1G742/剧本与交互拆解.md) · [循环看反扑](output/01_阿尔法vs伞_BV1JZ4y1G742/review.html#story=2) · [循环看相持](output/01_阿尔法vs伞_BV1JZ4y1G742/review.html#story=3) · [原创习作](output/01_阿尔法vs伞_BV1JZ4y1G742/剧本与交互拆解.md#最后一响)

## 文档入口

- [身体通用](动作规律/身体通用.md) · [持械共性](动作规律/持械共性.md) · [长刃](动作规律/长刃.md) · [伞](动作规律/伞.md)。各武器页分开维护身体适配和器物动作。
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
