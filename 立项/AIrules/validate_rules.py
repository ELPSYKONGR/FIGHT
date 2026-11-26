"""Validate the project rule registry and actor-agnostic interaction templates.

Design-time helper for the AIrules package. It reads YAML only and writes no files.
Requires Python 3.10+ and PyYAML; neither is a runtime dependency of the product.

    python -B validate_rules.py

Warnings point at references that cross into the theme rules, or at templates
that are not drafted yet. Errors mean the package itself is structurally
inconsistent and must not be frozen.
"""
from __future__ import annotations

import datetime as dt
from pathlib import Path
import re
import sys

if hasattr(sys.stdout, "reconfigure"):
    sys.stdout.reconfigure(encoding="utf-8")

try:
    import yaml
except ImportError:  # pragma: no cover - explicit developer message
    print("ERROR: PyYAML is required for this validator.")
    print("Install it in a design-time environment (pip install pyyaml); it is not a runtime dependency.")
    raise SystemExit(2)

ROOT = Path(__file__).resolve().parent
RULE_LEVELS = {"MUST", "MUST_NOT", "SHOULD", "SHOULD_NOT", "MAY", "TBD"}
RULE_STATUS = {"draft", "structured", "reviewed", "implementable", "verified", "frozen", "deprecated"}
IMPLEMENTATION = {"current", "partial", "planned", "none"}
SCOPES = {"global", "music", "story", "space", "interaction", "character", "weapon",
          "impact", "camera", "sound", "render", "text", "director", "implementation",
          "cast", "group"}
METHODS = {"auto", "manual", "auto+manual"}
TEMPLATE_STATUS = {"draft", "structured", "reviewed", "verified", "frozen", "deprecated"}
TEMPLATE_TYPES = {"solo", "pair", "group"}
RESULTS = {"clash", "parry", "hit", "whiff", "dodge", "grind"}
FACING = {"toward_opponent", "away_from_opponent", "neutral"}
FEET = {"L", "R", "both", "air"}
WEIGHTS = {"front", "back", "both"}
GRIPS = {"one_hand", "two_hand"}
HEIGHTS = {"H", "M", "L"}

errors: list[str] = []
warnings: list[str] = []


def fail(message: str) -> None:
    errors.append(message)


def warn(message: str) -> None:
    warnings.append(message)


def require(mapping: dict, keys: list[str], label: str) -> bool:
    missing = [key for key in keys if key not in mapping]
    if missing:
        fail(f"{label}: missing {', '.join(missing)}")
        return False
    return True


def is_iso_date(value) -> bool:
    if isinstance(value, dt.date):
        return True
    if not isinstance(value, str):
        return False
    try:
        dt.date.fromisoformat(value)
        return True
    except ValueError:
        return False


def is_number(value) -> bool:
    return isinstance(value, (int, float)) and not isinstance(value, bool)


def is_pair(value) -> bool:
    return isinstance(value, list) and len(value) == 2 and all(is_number(item) for item in value)


def is_pair_ordered(value) -> bool:
    return is_pair(value) and value[0] <= value[1]


def load(path: Path):
    try:
        return yaml.safe_load(path.read_text(encoding="utf-8"))
    except Exception as exc:  # noqa: BLE001 - report the concrete parse error
        fail(f"{path.name}: YAML parse failed: {exc}")
        return None


def validate_registry(document: dict) -> tuple[dict, dict]:
    if not isinstance(document, dict):
        fail("rules.yaml: top level must be a mapping")
        return {}, {}

    required_top = ["schema_version", "rulebook_version", "updated", "status", "checks", "rules"]
    require(document, required_top, "rules.yaml")
    if document.get("schema_version") != 1:
        fail("rules.yaml: schema_version must be 1")
    if not is_iso_date(document.get("updated")):
        fail("rules.yaml: updated must be YYYY-MM-DD")

    checks: dict[str, dict] = {}
    for index, check in enumerate(document.get("checks") or []):
        label = f"checks[{index}]"
        if not isinstance(check, dict):
            fail(f"{label}: must be a mapping")
            continue
        if not require(check, ["id", "title", "method", "pass", "evidence"], label):
            continue
        identifier = check["id"]
        if not isinstance(identifier, str) or not re.fullmatch(r"(QA-)?[A-Z]{2,10}-\d{2}", identifier):
            fail(f"{label}: id must look like QA-TIME-01 or GEO-01")
        if identifier in checks:
            fail(f"{label}: duplicate check id {identifier}")
        if check["method"] not in METHODS:
            fail(f"{label}: method must be one of {sorted(METHODS)}")
        checks[identifier] = check

    rules: dict[str, dict] = {}
    for index, rule in enumerate(document.get("rules") or []):
        label = f"rules[{index}]"
        if not isinstance(rule, dict):
            fail(f"{label}: must be a mapping")
            continue
        required = ["id", "title", "level", "status", "implementation", "scope", "statement",
                    "inputs", "outputs", "fallback", "checks", "milestone", "version", "updated"]
        if not require(rule, required, label):
            continue
        identifier = rule["id"]
        if not isinstance(identifier, str) or not re.fullmatch(r"[A-Z][A-Z0-9]{0,3}(-[A-Z0-9]{1,8}){0,2}", identifier):
            fail(f"{label}: invalid rule id {identifier!r}")
        if identifier in rules:
            fail(f"{label}: duplicate rule id {identifier}")
        if rule["level"] not in RULE_LEVELS:
            fail(f"{label}: invalid level {rule['level']!r}")
        if rule["status"] not in RULE_STATUS:
            fail(f"{label}: invalid status {rule['status']!r}")
        if rule["implementation"] not in IMPLEMENTATION:
            fail(f"{label}: invalid implementation {rule['implementation']!r}")
        if rule["scope"] not in SCOPES:
            fail(f"{label}: invalid scope {rule['scope']!r}")
        if not isinstance(rule["statement"], str) or len(rule["statement"]) < 10:
            fail(f"{label}: statement is too short")
        for field in ("inputs", "outputs", "fallback", "checks"):
            value = rule[field]
            if not isinstance(value, list) or not value:
                fail(f"{label}: {field} must be a non-empty list")
        if rule["milestone"] != "none" and not re.fullmatch(r"[A-E]", str(rule["milestone"])):
            fail(f"{label}: milestone must be A-E or none")
        if not re.fullmatch(r"\d+\.\d+\.\d+", str(rule["version"])):
            fail(f"{label}: version must be MAJOR.MINOR.PATCH")
        if not is_iso_date(rule["updated"]):
            fail(f"{label}: updated must be YYYY-MM-DD")
        if rule["level"] in {"MUST", "MUST_NOT"} and not rule["checks"]:
            fail(f"{label}: MUST rules need at least one check")
        rules[identifier] = rule

    for identifier, rule in rules.items():
        for check_id in rule.get("checks") or []:
            if check_id not in checks:
                fail(f"{identifier}: unknown check {check_id!r}")
        for conflict in rule.get("conflicts") or []:
            if conflict not in rules:
                warn(f"{identifier}: conflict {conflict!r} is not in this registry (may live in theme rules)")
        for field in ("code", "tests", "evidence"):
            value = rule.get(field, [])
            if not isinstance(value, list):
                fail(f"{identifier}: {field} must be a list")
        for entry in rule.get("code") or []:
            if not isinstance(entry, str) or "/" in entry or "\\" in entry:
                fail(f"{identifier}: code must be a logical module id, not a file path: {entry!r}")

    return rules, checks


def validate_support(value, label: str) -> None:
    if not isinstance(value, dict) or value.get("foot") not in FEET or value.get("weight") not in WEIGHTS:
        fail(f"{label}: support must contain a valid foot and weight")


def validate_weapon(value, label: str) -> None:
    if not isinstance(value, dict) or value.get("grip") not in GRIPS \
            or value.get("height") not in HEIGHTS or not is_number(value.get("blade_angle_deg")):
        fail(f"{label}: weapon must contain grip, blade_angle_deg and height")


def validate_actor_state(value, label: str, with_pressure: bool) -> None:
    if not isinstance(value, dict):
        fail(f"{label}: must be a mapping")
        return
    if value.get("facing") not in FACING:
        fail(f"{label}: facing is invalid")
    if not is_pair(value.get("velocity_px_s")):
        fail(f"{label}: velocity_px_s must be [min,max]")
    if not value.get("stance"):
        fail(f"{label}: stance is missing")
    validate_support(value.get("support"), f"{label}.support")
    validate_weapon(value.get("weapon"), f"{label}.weapon")
    if with_pressure:
        pressure = value.get("pressure")
        if not is_pair(pressure) or not all(0 <= item <= 1 for item in pressure):
            fail(f"{label}: pressure must be [0..1, 0..1]")


def validate_distances(value, roles: set[str], label: str) -> None:
    if not isinstance(value, list) or not value:
        fail(f"{label} must be a non-empty list")
        return
    seen = set()
    for index, item in enumerate(value):
        item_label = f"{label}[{index}]"
        if not isinstance(item, dict):
            fail(f"{item_label}: must be a mapping")
            continue
        between = item.get("between")
        if not isinstance(between, list) or len(between) != 2 or any(role not in roles for role in between):
            fail(f"{item_label}: between must reference two known roles")
            continue
        pair = tuple(between)
        if pair in seen:
            warn(f"{item_label}: duplicate distance pair {pair}")
        seen.add(pair)
        if not is_number(item.get("min_px")) or not is_number(item.get("max_px")):
            fail(f"{item_label}: min_px/max_px must be numbers")
        elif item["min_px"] > item["max_px"]:
            fail(f"{item_label}: min_px > max_px")


def validate_contacts(value, roles: set[str], label: str) -> set[str]:
    if not isinstance(value, list):
        fail(f"{label} must be a list")
        return set()
    identifiers = set()
    primary_count = 0
    for index, item in enumerate(value):
        item_label = f"{label}[{index}]"
        if not isinstance(item, dict):
            fail(f"{item_label}: must be a mapping")
            continue
        identifier = item.get("id")
        if not isinstance(identifier, str) or not re.fullmatch(r"c[0-9]{1,2}", identifier):
            fail(f"{item_label}: id must look like c1")
        elif identifier in identifiers:
            fail(f"{item_label}: duplicate contact id {identifier}")
        identifiers.add(identifier)
        group = item.get("contact_group")
        if group is not None and (not isinstance(group, str) or not re.fullmatch(r"g[0-9]{1,2}", group)):
            fail(f"{item_label}: contact_group must look like g1")
        between = item.get("between")
        if not isinstance(between, list) or len(between) != 2 or any(role not in roles for role in between):
            fail(f"{item_label}: between must reference two known roles")
        if not is_number(item.get("at")):
            fail(f"{item_label}: at must be a number")
        if item.get("type") not in {"blade_blade", "blade_body", "body_body", "none"}:
            fail(f"{item_label}: type is invalid")
        if item.get("point") not in {"shared", "attacker", "defender"}:
            fail(f"{item_label}: point is invalid")
        if not is_number(item.get("tolerance_px")) or item["tolerance_px"] < 0:
            fail(f"{item_label}: tolerance_px must be >= 0")
        if not isinstance(item.get("primary"), bool):
            fail(f"{item_label}: primary must be boolean")
        elif item["primary"]:
            primary_count += 1
        sweep = item.get("sweep")
        if sweep is not None:
            if not isinstance(sweep, dict) or sweep.get("shape") not in {"arc", "capsule", "point"} \
                    or sweep.get("height") not in HEIGHTS:
                fail(f"{item_label}: sweep is invalid")
            else:
                for key in ("radius_px", "arc_deg"):
                    if key in sweep and not is_pair_ordered(sweep[key]):
                        fail(f"{item_label}: sweep.{key} must be an ordered [min,max]")
        region = item.get("hit_region")
        if region is not None:
            if not isinstance(region, dict) or not region.get("defender") or not region.get("weapon"):
                fail(f"{item_label}: hit_region must contain defender and weapon")
    if identifiers and primary_count != 1:
        fail(f"{label}: exactly one contact must be primary (found {primary_count})")
    return identifiers


def validate_results(value, roles: set[str], contact_ids: set[str], label: str) -> None:
    if not isinstance(value, list):
        fail(f"{label} must be a list")
        return
    seen_contacts = set()
    for index, item in enumerate(value):
        item_label = f"{label}[{index}]"
        if not isinstance(item, dict):
            fail(f"{item_label}: must be a mapping")
            continue
        contact = item.get("contact")
        if contact not in contact_ids:
            fail(f"{item_label}: unknown contact {contact!r}")
        else:
            seen_contacts.add(contact)
        outcomes = item.get("outcomes")
        if not isinstance(outcomes, list) or not outcomes:
            fail(f"{item_label}: outcomes must be a non-empty list")
            continue
        for outcome_index, outcome in enumerate(outcomes):
            outcome_label = f"{item_label}.outcomes[{outcome_index}]"
            if not isinstance(outcome, dict):
                fail(f"{outcome_label}: must be a mapping")
                continue
            if outcome.get("role") not in roles:
                fail(f"{outcome_label}: unknown role {outcome.get('role')!r}")
            if outcome.get("result") not in RESULTS:
                fail(f"{outcome_label}: invalid result")
            allowed = outcome.get("allowed")
            if not isinstance(allowed, list) or not allowed or not set(allowed) <= RESULTS:
                fail(f"{outcome_label}: allowed must be a non-empty subset of results")
            elif outcome.get("result") not in allowed:
                fail(f"{outcome_label}: result must be in allowed")
    missing = contact_ids - seen_contacts
    if missing:
        warn(f"{label}: contacts without results: {sorted(missing)}")


def validate_template(path: Path, document: dict, rules: dict, checks: dict,
                      known_template_ids: set[str], seen_template_ids: set[str]) -> None:
    label = path.name
    if not isinstance(document, dict):
        fail(f"{label}: top level must be a mapping")
        return
    required = ["schema_version", "id", "name", "version", "template_type", "actor_count",
                "status", "level", "weapons", "participants", "teams", "intent",
                "derives_from", "entry", "timing_s", "contacts", "results", "exit",
                "focus", "fallback", "checks", "owner", "updated"]
    if not require(document, required, label):
        return
    if document["schema_version"] != 2:
        fail(f"{label}: schema_version must be 2")
    identifier = document["id"]
    if not isinstance(identifier, str) or not re.fullmatch(r"(INT|GRP)-\d{2}[a-z]?", identifier):
        fail(f"{label}: invalid id {identifier!r}")
    if identifier in seen_template_ids:
        fail(f"{label}: duplicate template id {identifier}")
    seen_template_ids.add(identifier)
    if document["status"] not in TEMPLATE_STATUS:
        fail(f"{label}: invalid status {document['status']!r}")
    if document["level"] not in {"MUST", "SHOULD", "MAY", "TBD"}:
        fail(f"{label}: invalid level {document['level']!r}")
    if document["template_type"] not in TEMPLATE_TYPES:
        fail(f"{label}: invalid template_type {document['template_type']!r}")
    if not re.fullmatch(r"\d+\.\d+\.\d+", str(document["version"])):
        fail(f"{label}: version must be MAJOR.MINOR.PATCH")
    if not is_iso_date(document["updated"]):
        fail(f"{label}: updated must be YYYY-MM-DD")
    if not isinstance(document["weapons"], list) or not document["weapons"]:
        fail(f"{label}: weapons must be a non-empty list")
    if not isinstance(document["derives_from"], list) or not document["derives_from"]:
        fail(f"{label}: derives_from must be a non-empty list")
    for rule_id in document["derives_from"]:
        if rule_id not in rules:
            warn(f"{label}: derives_from {rule_id!r} is not in this registry")
    for check_id in document.get("checks") or []:
        if check_id not in checks:
            fail(f"{label}: unknown check {check_id!r}")

    count = document["actor_count"]
    if not isinstance(count, dict) or not isinstance(count.get("min"), int) or not isinstance(count.get("max"), int):
        fail(f"{label}: actor_count must contain integer min/max")
        count = {"min": 0, "max": 0}
    elif count["min"] < 1 or count["max"] < count["min"]:
        fail(f"{label}: actor_count must satisfy 1 <= min <= max")
    if document["template_type"] == "solo" and not (count["min"] == 1 and count["max"] == 1):
        fail(f"{label}: solo templates need actor_count 1..1")
    if document["template_type"] == "pair" and not (count["min"] == 2 and count["max"] == 2):
        fail(f"{label}: pair templates need actor_count 2..2")
    if document["template_type"] == "group" and count["min"] < 3:
        fail(f"{label}: group templates need actor_count min >= 3")

    participants = document["participants"]
    if not isinstance(participants, list) or not participants:
        fail(f"{label}: participants must be a non-empty list")
        participants = []
    roles: list[str] = []
    for index, participant in enumerate(participants):
        item_label = f"{label}.participants[{index}]"
        if not isinstance(participant, dict) or not participant.get("role") or not participant.get("actor"):
            fail(f"{item_label}: needs role and actor")
            continue
        role = participant["role"]
        if not isinstance(role, str) or not re.fullmatch(r"[a-z][a-z0-9_]{1,20}", role):
            fail(f"{item_label}: invalid role {role!r}")
        if role in roles:
            fail(f"{item_label}: duplicate role {role}")
        roles.append(role)
    if len(participants) < count["min"] or len(participants) > count["max"]:
        fail(f"{label}: participants count {len(participants)} outside actor_count")

    teams = document["teams"]
    team_ids: set[str] = set()
    team_roles: list[str] = []
    if not isinstance(teams, list) or not teams:
        fail(f"{label}: teams must be a non-empty list")
        teams = []
    for index, team in enumerate(teams):
        item_label = f"{label}.teams[{index}]"
        if not isinstance(team, dict) or not team.get("id") or not isinstance(team.get("roles"), list):
            fail(f"{item_label}: needs id and roles")
            continue
        team_id = team["id"]
        if not isinstance(team_id, str) or not re.fullmatch(r"[a-z][a-z0-9_]{1,20}", team_id):
            fail(f"{item_label}: invalid team id {team_id!r}")
        if team_id in team_ids:
            fail(f"{item_label}: duplicate team id {team_id}")
        team_ids.add(team_id)
        for role in team["roles"]:
            if role not in roles:
                fail(f"{item_label}: unknown role {role!r}")
            if role in team_roles:
                fail(f"{item_label}: role {role!r} belongs to more than one team")
            team_roles.append(role)
    if set(team_roles) != set(roles):
        missing = sorted(set(roles) - set(team_roles))
        extra = sorted(set(team_roles) - set(roles))
        fail(f"{label}: teams must cover every role once; missing={missing}, extra={extra}")

    entry = document["entry"]
    if not isinstance(entry, dict):
        fail(f"{label}: entry must be a mapping")
        entry = {}
    actors = entry.get("actors")
    if not isinstance(actors, dict) or set(actors) != set(roles):
        fail(f"{label}: entry.actors keys must match participants roles")
    else:
        for role, state in actors.items():
            validate_actor_state(state, f"{label}.entry.actors.{role}", with_pressure=True)
    validate_distances(entry.get("distances"), set(roles), f"{label}.entry.distances")
    advantage = entry.get("advantage")
    if not isinstance(advantage, list) or not advantage:
        fail(f"{label}: entry.advantage must be a non-empty list")
    else:
        for holder in advantage:
            if holder != "neutral" and holder not in team_ids:
                fail(f"{label}: entry.advantage references unknown team {holder!r}")

    timing = document["timing_s"]
    if not isinstance(timing, dict):
        fail(f"{label}: timing_s must be a mapping")
        timing = {}
    for key in ("window", "contact", "hitstop", "recovery", "cancel_after_s",
                "min_lead_s", "min_gap_to_next_anchor_s"):
        if key not in timing:
            fail(f"{label}: timing_s.{key} is missing")
    for key in ("window", "hitstop", "recovery"):
        if not is_pair_ordered(timing.get(key)):
            fail(f"{label}: timing_s.{key} must be an ordered [min,max]")
    if not is_number(timing.get("contact")):
        fail(f"{label}: timing_s.contact must be a number")
    for key in ("cancel_after_s", "min_lead_s", "min_gap_to_next_anchor_s"):
        if not is_number(timing.get(key)) or timing[key] < 0:
            fail(f"{label}: timing_s.{key} must be a non-negative number")
    hitstop = timing.get("hitstop") or [0, 0]
    recovery = timing.get("recovery") or [0, 0]
    if is_number(timing.get("min_gap_to_next_anchor_s")) \
            and timing["min_gap_to_next_anchor_s"] < hitstop[1] + recovery[0]:
        warn(f"{label}: min_gap_to_next_anchor_s is smaller than hitstop max + recovery min")

    contact_ids = validate_contacts(document["contacts"], set(roles), f"{label}.contacts")
    validate_results(document["results"], set(roles), contact_ids, f"{label}.results")

    exit_state = document["exit"]
    if not isinstance(exit_state, dict):
        fail(f"{label}: exit must be a mapping")
        exit_state = {}
    exit_actors = exit_state.get("actors")
    if not isinstance(exit_actors, dict) or set(exit_actors) != set(roles):
        fail(f"{label}: exit.actors keys must match participants roles")
    else:
        for role, state in exit_actors.items():
            validate_actor_state(state, f"{label}.exit.actors.{role}", with_pressure=False)
    validate_distances(exit_state.get("distances"), set(roles), f"{label}.exit.distances")
    advantage_delta = exit_state.get("advantage_delta")
    if not isinstance(advantage_delta, dict) or "to" not in advantage_delta:
        fail(f"{label}: exit.advantage_delta needs to")
    elif advantage_delta["to"] is not None and advantage_delta["to"] not in team_ids:
        fail(f"{label}: exit.advantage_delta.to references unknown team {advantage_delta['to']!r}")
    pressure = exit_state.get("pressure_delta")
    if not isinstance(pressure, dict) or set(pressure) != set(roles):
        fail(f"{label}: exit.pressure_delta keys must match participants roles")
    else:
        for role, value in pressure.items():
            if not is_number(value) or not -1 <= value <= 1:
                fail(f"{label}: exit.pressure_delta.{role} must be within -1..1")

    focus = document["focus"]
    if not isinstance(focus, dict):
        fail(f"{label}: focus must be a mapping")
    else:
        for key in ("primary", "secondary"):
            value = focus.get(key)
            if not isinstance(value, list):
                fail(f"{label}: focus.{key} must be a list")
                continue
            if key == "primary" and not value:
                fail(f"{label}: focus.primary must be non-empty")
            for target in value:
                if target not in roles:
                    fail(f"{label}: focus.{key} references unknown role {target!r}")

    fallbacks = document["fallback"]
    if not isinstance(fallbacks, list) or not fallbacks:
        fail(f"{label}: fallback must be a non-empty list")
    else:
        for index, item in enumerate(fallbacks):
            item_label = f"{label}.fallback[{index}]"
            if not isinstance(item, dict) or not item.get("when"):
                fail(f"{item_label}: needs when and template/action")
                continue
            if ("template" in item) == ("action" in item):
                fail(f"{item_label}: needs exactly one of template/action")
            if item.get("scope") not in {None, "global", "role"}:
                fail(f"{item_label}: scope must be global or role")
            if "template" in item and item["template"] not in known_template_ids:
                warn(f"{label}: fallback template {item['template']!r} is not drafted yet")

    calibration = document.get("calibration")
    if calibration is not None:
        if not isinstance(calibration, dict) or not require(calibration, ["status", "source", "notes"], f"{label}.calibration"):
            pass
        elif calibration["status"] not in {"initial_from_baseline", "paper", "measured", "tbd"}:
            fail(f"{label}: calibration.status is invalid")

    implementation = document.get("implementation")
    if implementation is not None:
        if not isinstance(implementation, dict) or not require(implementation, ["code", "tests", "milestone"], f"{label}.implementation"):
            pass
        else:
            if not isinstance(implementation["code"], list) or not isinstance(implementation["tests"], list):
                fail(f"{label}: implementation.code/tests must be lists")
            else:
                for entry in implementation["code"]:
                    if not isinstance(entry, str) or "/" in entry or "\\" in entry:
                        fail(f"{label}: implementation.code must be a logical module id, not a file path: {entry!r}")
            if implementation["milestone"] != "none" and not re.fullmatch(r"[A-E]", str(implementation["milestone"])):
                fail(f"{label}: implementation.milestone must be A-E or none")


def main() -> int:
    registry_path = ROOT / "rules.yaml"
    if not registry_path.is_file():
        print(f"ERROR: missing {registry_path}")
        return 1
    document = load(registry_path)
    if document is None:
        return 1
    rules, checks = validate_registry(document)

    template_paths = sorted((ROOT / "20_交互模板").glob("*.yaml"))
    loaded_templates = []
    known_template_ids: set[str] = set()
    for path in template_paths:
        template = load(path)
        if template is not None:
            loaded_templates.append((path, template))
            if isinstance(template, dict) and isinstance(template.get("id"), str):
                known_template_ids.add(template["id"])

    seen_template_ids: set[str] = set()
    for path, template in loaded_templates:
        validate_template(path, template, rules, checks, known_template_ids, seen_template_ids)

    print(f"OK: {len(rules)} rules, {len(checks)} checks, {len(template_paths)} templates")
    for message in warnings:
        print(f"WARN: {message}")
    for message in errors:
        print(f"ERROR: {message}")
    if errors:
        return 1
    print("Package structure is consistent.")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
