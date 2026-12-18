# 武侠交手文字参考

2026-12-18 收录。主仓库保存四个 Git 子模块的固定提交、两份检索文本和一份代码摘录。检索文本和摘录不重复计入学习样本。见[单篇笔记](../../analysis/text-output/README.md)和[四库交手研究](../../analysis/text-output/四库交手研究.md)。

## 恢复原文

首次克隆时带上子模块，完成后可离线阅读。

```powershell
git clone --branch solo-motion --recurse-submodules --shallow-submodules https://github.com/ELPSYKONGR/FIGHT.git
```

已有工程在拉取更新后，从工程根目录执行以下命令。若此前手动部署过旧快照，先将旧的 `reference/text-description/github/` 备份到工程外，再拉取更新，以免同名文件冲突。已有正常子模块的工作区无需移动。

```powershell
git submodule update --init --recursive --depth 1 -- reference/text-description/github
git submodule status --recursive
```

首次恢复需要访问 GitHub。状态应列出四库及 mud 引用的 [mudcore](https://github.com/mudcore/mudcore/tree/67e0bace181ec162e17b0f422813af2862a133ea)，每行以空格开头。`-` 表示尚未初始化，`+` 表示检出版本与父仓库记录不同。按当前分析版本恢复时不要加 `--remote`。上游脚本和技能仅作阅读材料，恢复原文无需执行它们。

## 先看交手结果

- [招式与应对](招式与应对.txt) 收录 432 条闪避与招架、2,929 条出招。先搜“偏了几寸”“身子一侧”“架开”，比较距离不足、主动避让、兵器接触。每条带文件名和行号，回查 [武功原文](mud/kungfu/skill/)。仅摘取顶层文件中符合单行格式的字符串，保留重复项。
- [招式双栏](招式双栏.txt) 逐条展开 [骆驼大乱斗的原始数据](Luotuo-Fighter/demo_code/LuotuoFighter.txt)，共 86 组。搜“两栏相同”可找到 19 组文本完全一致的记录。字段名不足以证明发生了接触或落空。

## 按问题找原文

| 想看什么 | 文件 |
| --- | --- |
| 同一击没碰到，谁动了 | [基础闪避](mud/kungfu/skill/dodge.c) · [青蝠身法](mud/kungfu/skill/qingfu-shenfa.c) · [基础招架](mud/kungfu/skill/parry.c) |
| 同一招如何写两种回应 | [棒法缠字诀，第 45–56 行](mud/kungfu/skill/dagou-bang/chan.c) · [剑法缠字诀，第 40–50 行](mud/kungfu/skill/taiji-jian/chan.c) |
| 怎样写步法和剑路 | [太极剑](mud/kungfu/skill/taiji-jian.c) · [华山剑法](mud/kungfu/skill/huashan-jian.c) |
| 怎样写清格挡位置和反馈 | [武戏设计与描述库，第六、七节](ai-film-general-skill/references/seedance-action-design-library.md) · [水域突袭，镜头 6](ai-film-general-skill/references/seedance-cases-action-vfx.md) |
| 一方的动作怎样改变另一方的选择 | [交手编排](skill-movie/action-choreography-reference/references/fight-system.md) · [回应逻辑](skill-movie/action-choreography-reference/references/exchange-response-logic.md) · [剧情与结果](skill-movie/action-choreography-reference/references/fight-dramaturgy-and-payoff.md) |
| 如何对照招式的两种描述 | [骆驼大乱斗，第 297 行起](Luotuo-Fighter/README.md) |

## 固定版本

| 上游提交 | 阅读入口 | 仓库文件数 |
| --- | --- | ---: |
| [oiuv/mud · 26649c78](https://github.com/oiuv/mud/tree/26649c7834168a4b2cf0380ec773430fd47d49aa) | [说明](mud/README.md)、[战斗逻辑](mud/adm/daemons/combatd.c)、[锤法](mud/kungfu/skill/hanshan-chuifa/zhen.lpc) | 13,098 |
| [AAAAAAAJ/ai-film-general-skill · efedff4c](https://github.com/AAAAAAAJ/ai-film-general-skill/tree/efedff4cf16f8bef8476945c2e3c95d48779cc26) | [说明](ai-film-general-skill/README.md)、[描述粒度](ai-film-general-skill/references/prompt-granularity-contract.md) | 42 |
| [snowfrost/skill-movie · 69f6db67](https://github.com/snowfrost/skill-movie/tree/69f6db670ecf305e84f199e418bddbf2c1d988fe) | [说明](skill-movie/README.md)、[交手密度](skill-movie/action-rhythm-editing/references/close-exchange-density.md) | 993 |
| [LC1332/Luotuo-Fighter · 908febac](https://github.com/LC1332/Luotuo-Fighter/tree/908febaccc872ad800d0358f200389ed83a393fb) | [说明](Luotuo-Fighter/README.md)、[战报示例](Luotuo-Fighter/figures/BattleExample.pptx) | 30 |

四库共 14,163 个文件，mudcore 另计 415 个。提交号由主仓库和 mud 的 Git 记录固定，远端地址见[子模块配置](../../../.gitmodules)。

## 检索文本与代码摘录的来源

- 《招式与应对》摘排自上表 oiuv/mud 的武功目录，补充组别、文件名和行号。Copyright (c) 2022 mud.ren，保留 [MIT 许可](LICENSE-mud.txt)。
- 《招式双栏》按字段重新编排自 LC1332《骆驼大乱斗》的[招式数据](https://github.com/LC1332/Luotuo-Fighter/blob/908febaccc872ad800d0358f200389ed83a393fb/demo_code/LuotuoFighter.txt)，补充原行号与双栏对照。[上游说明](https://github.com/LC1332/Luotuo-Fighter/tree/908febaccc872ad800d0358f200389ed83a393fb)将数据标为 [CC BY-NC 4.0](https://creativecommons.org/licenses/by-nc/4.0/)，用于非商业学习。
- [战报单元摘录](print_DND_fighter_baichuan.ipynb.cell12.txt)单独摘出 LC1332 [笔记本](https://github.com/LC1332/Luotuo-Fighter/blob/908febaccc872ad800d0358f200389ed83a393fb/demo_code/print_DND_fighter_baichuan.ipynb)第 12 单元，供 TXT-0025 对读，保留 [Apache 2.0 许可](LICENSE-Luotuo-Fighter.txt)。
