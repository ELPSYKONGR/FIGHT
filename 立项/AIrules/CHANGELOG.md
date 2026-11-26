# AIrules 规则包变更记录

遵循[工程开发通用标准](工程开发通用标准ENGINEERING_STANDARD_ENHANCED_v2.1.md) §3 变更记录约定，记录独立规则包的版本演进与校验状态。

## [1.1.2-draft] - 2026-11-26

- **规则与检查项**：15 条规则、19 个检查项、2 个交互模板（13 条 `structured`、2 条 `draft`，全部 `implementation: planned`，`reviewed 0/15`）。
- **新增**：`B13` 接触身份、结果与持续区间；检查项 `QA-CONTACT-01`、`QA-AV-01`；`12_首轮纸面用例.md` 扩充固定夹具 `F01`、`P01-E`/`P01-N` 与反例 `N01–N04`。
- **修复与口径统一**：
  - `G09` 补齐独立正文后升为 `structured`，`K11`/`S11` 保持 `draft`。
  - 放开 `validate_rules.py` 对双人/多人模板零接触的强制限制，与 `P02`/`N02` 契约一致。
  - 在 `10_决策流水线.md` §4 明确 `exact` 与 `within_tolerance` 锁定语义，在 `F01` 显式声明 `lock_mode: exact`。
  - 明确 Schema（`schema/*.schema.json`）为语义事实源，手写校验脚本只覆盖结构子集，彻底对齐排入 B 阶段。
- **校验输出**：`OK: 15 rules, 19 checks, 2 templates`（退出码 `0`，31 条跨主题/未制模板 WARN）。

## [1.1.1-draft] - 2026-11-25

- **规则与检查项**：14 条规则、17 个检查项、2 个交互模板（新增 `M12` 音乐输入契约、`D08` 导演试算与候选回退，及 `QA-MUSIC-02`、`QA-ROLLBACK-01`）。
- **新增文档**：`10_决策流水线.md`、`11_状态机.md`、`12_首轮纸面用例.md`。
- **路径与状态清理**：剥离旧工程文件路径引用，统一 `implementation: planned`（历史 `partial` 仅作旧工程参考）；解除 `00_术语与单位.md` 中 `implementable` 定义与 `code` 字段的互斥死锁。
- **校验输出**：`OK: 14 rules, 17 checks, 2 templates`（退出码 `0`，31 条 WARN）。

## [1.1.0-draft] - 2026-11-25（初始独立样张）

- **规则与检查项**：12 条规则、15 个检查项、2 个交互模板（`INT-01_横斩格挡.yaml`、`GRP-01_二打一.yaml`）。
- **历史校验记录**：使用隔离 Python 3.11.2 与 PyYAML 6.0.4 运行 `validate_rules.py`，退出码 `0`，输出 `OK: 12 rules, 15 checks, 2 templates`，共 31 条 WARN。
