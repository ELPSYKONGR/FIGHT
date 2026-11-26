"""立项包文档一致性检查脚本（零外部依赖）。

与 AIrules/validate_rules.py 分工：
- validate_rules.py：校验 YAML 规则结构、Schema 与模板引用。
- check_docs.py：校验文档相对链接、[本机] 路径、多处规则/检查计数同步，以及禁用词拦截。

用法：
    python check_docs.py
"""
from __future__ import annotations

from pathlib import Path
import re
import sys

if hasattr(sys.stdout, "reconfigure"):
    sys.stdout.reconfigure(encoding="utf-8")

ROOT = Path(__file__).resolve().parent
RULES_YAML = ROOT / "AIrules" / "rules.yaml"
README_MD = ROOT / "AIrules" / "README.md"
MATRIX_MD = ROOT / "AIrules" / "30_验收矩阵.md"
COMPENDIUM_MD = ROOT / "需求与规则汇编.md"

# 历史评审意见允许引用旧词，不参与禁用词拦截
FORBIDDEN_PATTERNS = [
    ("评审", "已改为 审定（主持人）/ 核验（AI）/ 检查（脚本），历史引用请写「原评审意见」等白名单短语"),
    ("规则总索引", "请改为 需求与规则汇编"),
    ("RULEBOOK.md", "已废弃文件引用"),
    ("rules-v1.1", "旧目录名，请改为 AIrules"),
    ("implementation: partial", "新工程为零代码，应统一为 planned"),
    ("两名评审", "已改为单人主持人 + AI 审定模式"),
    ("两位评审", "已改为单人主持人 + AI 审定模式"),
    ("评审人一", "已改为单人主持人 + AI 审定模式"),
    ("评审人二", "已改为单人主持人 + AI 审定模式"),
]

ALLOW_LINE_MARKERS = ("原评审意见", "原时间容差评审", "既有功能评审结论")

LINK_RE = re.compile(r"!?\[[^\]]*\]\(([^)]+)\)")


def count_yaml_entities(yaml_path: Path) -> tuple[int, int]:
    """无需 PyYAML，按缩进结构统计 checks 与 rules 数量。"""
    text = yaml_path.read_text(encoding="utf-8")
    section = None
    checks_count = 0
    rules_count = 0
    for raw_line in text.splitlines():
        if raw_line.startswith("checks:"):
            section = "checks"
            continue
        if raw_line.startswith("rules:"):
            section = "rules"
            continue
        if re.match(r"^[a-z_]+:", raw_line):
            section = None
            continue
        if re.match(r"^  - id:\s+\S+", raw_line):
            if section == "checks":
                checks_count += 1
            elif section == "rules":
                rules_count += 1
    return rules_count, checks_count


def check_links(errors: list[str], warnings: list[str]) -> int:
    """检查所有 .md 文件的相对链接与 [本机] 绝对路径。"""
    checked = 0
    for md_file in sorted(ROOT.rglob("*.md")):
        if md_file.name.startswith("立项评审意见_"):
            continue
        checked += 1
        text = md_file.read_text(encoding="utf-8")
        for match in LINK_RE.finditer(text):
            target = match.group(1).strip()
            if target.startswith("<") and target.endswith(">"):
                target = target[1:-1]
            if target.startswith(("http://", "https://", "#")):
                continue
            target_path = target.split("#", 1)[0]
            if not target_path:
                continue
            # 绝对路径（[本机] 历史参考）只报 WARN，不阻断跨机迁移
            if re.match(r"^[A-Za-z]:[/\\]", target_path):
                if not Path(target_path).exists():
                    warnings.append(f"{md_file.relative_to(ROOT)}: 本机路径不存在 -> {target_path}")
                continue
            resolved = (md_file.parent / target_path).resolve()
            if not resolved.exists():
                errors.append(f"{md_file.relative_to(ROOT)}: 断链 -> {target}")
    return checked


def check_counts(errors: list[str], rules_count: int, checks_count: int) -> None:
    """比对 rules.yaml 实际计数与三处文档声明。"""
    checks = [
        (README_MD, rf"{rules_count}\s*条规则[、,，]\s*{checks_count}\s*个检查项", "AIrules/README.md"),
        (MATRIX_MD, rf"reviewed\s+\d+\s*/\s*{rules_count}.*?共\s*{rules_count}\s*条注册规则", "AIrules/30_验收矩阵.md"),
        (COMPENDIUM_MD, rf"{rules_count}\s*条规则[、,，]\s*{checks_count}\s*个检查项", "需求与规则汇编.md"),
    ]
    for path, pattern, label in checks:
        text = path.read_text(encoding="utf-8")
        if not re.search(pattern, text):
            errors.append(f"{label}: 计数与 rules.yaml ({rules_count} 条规则, {checks_count} 个检查项) 不一致")

    # 额外检查 30_验收矩阵 §1 主表行数是否等于 checks_count
    matrix_text = MATRIX_MD.read_text(encoding="utf-8")
    in_table = False
    table_rows = 0
    for line in matrix_text.splitlines():
        if line.startswith("## 1. 检查项"):
            in_table = True
            continue
        if in_table and line.startswith("## "):
            break
        if in_table and re.match(r"^\|\s*(QA|GEO|FOOT|FX|STATE)-[A-Z0-9-]+\s*\|", line):
            table_rows += 1
    if table_rows != checks_count:
        errors.append(f"AIrules/30_验收矩阵.md §1 主表有 {table_rows} 行，与 rules.yaml ({checks_count} 个检查项) 不一致")


def check_forbidden(errors: list[str]) -> None:
    """扫描正文中不应残留的旧词或矛盾标记。"""
    for ext in ("*.md", "*.yaml"):
        for file_path in sorted(ROOT.rglob(ext)):
            if file_path.name.startswith("立项评审意见_"):
                continue
            text = file_path.read_text(encoding="utf-8")
            for idx, line in enumerate(text.splitlines(), start=1):
                if any(marker in line for marker in ALLOW_LINE_MARKERS):
                    continue
                for token, hint in FORBIDDEN_PATTERNS:
                    if token in line:
                        errors.append(f"{file_path.relative_to(ROOT)}:{idx}: 命中禁用词 '{token}' ({hint})")


def main() -> int:
    errors: list[str] = []
    warnings: list[str] = []

    rules_count, checks_count = count_yaml_entities(RULES_YAML)
    md_checked = check_links(errors, warnings)
    check_counts(errors, rules_count, checks_count)
    check_forbidden(errors)

    for w in warnings:
        print(f"WARN: {w}")
    for e in errors:
        print(f"ERROR: {e}")

    if errors:
        print(f"FAILED: {len(errors)} error(s), {len(warnings)} warning(s).")
        return 1

    print(f"OK: {md_checked} markdown files checked, {rules_count} rules & {checks_count} checks synced, 0 errors, {len(warnings)} warning(s).")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
