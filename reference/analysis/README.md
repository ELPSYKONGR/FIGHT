# FlashManFight 视频分析 1.0

本目录保存可复用的视频分析规则、流程和工具环境说明。临时测量与试筛选放在 `scratch/analysis/`，本批分析结果保存到 [output](output/)。原始视频、原始音频和已经确认的人工标注不在分析脚本中覆盖。

## 视频分析记录

- [视频分析索引](output/视频分析索引.xlsx) 按视频 ID 维护原片、结果目录、时间分段、单人动作和复核记录。原片和结果目录相对仓库根目录。
- VID-0001 阿尔法 vs 伞 · [全片解析](output/01_阿尔法vs伞_BV1JZ4y1G742/analysis_summary.md) · [重建与声音对照](output/01_阿尔法vs伞_BV1JZ4y1G742/review.html) · [原画逐帧查看](output/01_阿尔法vs伞_BV1JZ4y1G742/index.html) · [标准骨架试算](output/01_阿尔法vs伞_BV1JZ4y1G742/rig_comparison.png)

## 文档入口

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
