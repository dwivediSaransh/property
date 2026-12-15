#!/usr/bin/env python3
"""Validate the consolidated planning bundle, not application runtime behavior."""
from pathlib import Path
from collections import Counter, defaultdict, deque
import csv
import hashlib
import json
import re
import sys

ROOT = Path(__file__).resolve().parents[1]


def load(path):
    with (ROOT / path).open(encoding='utf-8-sig', newline='') as stream:
        return list(csv.DictReader(stream))


def save_view(path, rows, fields):
    with (ROOT / path).open('w', encoding='utf-8-sig', newline='') as stream:
        writer = csv.DictWriter(stream, fieldnames=fields)
        writer.writeheader()
        writer.writerows(rows)


def main():
    rows = load('backlog/MASTER_ISSUES.csv')
    dependencies = load('backlog/DEPENDENCIES.csv')
    errors = []
    check = lambda condition, message: errors.append(message) if not condition else None
    index = {r['Story ID']: r for r in rows}
    check(len(index) == len(rows), 'Duplicate issue IDs')
    counts = Counter(r['Issue Type'] for r in rows)
    check(counts == {'Epic': 92, 'Story': 588, 'Task': 1176}, 'Unexpected baseline issue inventory')
    check(all(r['Status'] == 'Not Started' for r in rows), 'Baseline implementation status changed; review evidence and update validation deliberately')
    edges = []
    graph = defaultdict(list)
    degree = {key: 0 for key in index}
    for row in rows:
        issue = row['Story ID']
        for predecessor in filter(None, re.split(r'[;,|\s]+', row['Dependencies'].strip())):
            edges.append((issue, predecessor))
            if predecessor not in index:
                errors.append(f'{issue}: unknown dependency {predecessor}')
            else:
                graph[predecessor].append(issue)
                degree[issue] += 1
        package = row['Agent Package']
        if row['Issue Type'] != 'Epic' or package:
            check(bool(package) and (ROOT / package).exists(), f'{issue}: missing agent package {package}')
        if row['Issue Type'] == 'Task':
            check(row['Parent'] in index and index[row['Parent']]['Issue Type'] == 'Story', f'{issue}: invalid parent')
        if row['Issue Type'] != 'Story':
            continue
        check(float(row['Estimate Minutes'] or 0) <= 60, f'{issue}: story exceeds 60 minutes')
        for key in ['AgentOps', 'Pseudocode', 'Tests', 'Handoff', 'Microtasks', 'Assignment Prompt']:
            path = ROOT / row[key]
            check(bool(row[key]) and path.is_file() and path.stat().st_size >= 300, f'{issue}: invalid {key} path')
        handoff = ROOT / row['Handoff']
        if handoff.is_file():
            data = json.loads(handoff.read_text(encoding='utf-8-sig'))
            check(not data['implementationVerified'] and not data['readyToImplement'], f'{issue}: handoff falsely asserts implementation/readiness')
        tests = ROOT / row['Tests']
        if tests.is_file():
            text = tests.read_text(encoding='utf-8-sig')
            for scenario in ['HAPPY', 'INVALID', 'DENIED', 'MISSING', 'RETRY', 'REGRESSION']:
                check(f'{issue}-{scenario}' in text, f'{issue}: missing planned scenario {scenario}')
    csv_edges = [(r['Issue ID'], r['Depends On']) for r in dependencies]
    check(Counter(edges) == Counter(csv_edges), 'Dependency CSV differs from master hard edges')
    check(len(csv_edges) == len(set(csv_edges)), 'Duplicate dependency edges')
    check(all(r['Dependency Type'] == 'Hard' for r in dependencies), 'Unexpected dependency type')
    queue = deque(key for key, value in degree.items() if value == 0)
    visited = 0
    while queue:
        key = queue.popleft()
        visited += 1
        for child in graph[key]:
            degree[child] -= 1
            if degree[child] == 0:
                queue.append(child)
    check(visited == len(rows), 'Dependency cycle')

    screens = load('backlog/Screen_API_Contracts.csv')
    bindings = load('backlog/UI_API_Field_Bindings.csv')
    check(len(screens) == 49, 'Unexpected screen count')
    check(len(bindings) == 369 and len({r['Element ID'] for r in bindings}) == 369, 'Field bindings missing/duplicated')
    check(all(r['API Contract State'] == 'PROPOSED - NOT IMPLEMENTED' for r in bindings), 'API implementation state changed')
    screen_inventory = load('design/screens/Screen_Inventory.csv')
    for screen in screen_inventory:
        code = screen['Screen ID']
        for device in ['desktop', 'mobile']:
            path = ROOT / 'design/wireframes' / device / (code + '.svg')
            check(path.is_file() and '<svg ' in path.read_text(encoding='utf-8'), f'Missing wireframe {code}/{device}')
        check((ROOT / 'design/screen-specs' / (code + '.md')).is_file(), f'Missing spec {code}')
    palette = json.loads((ROOT / 'design/tokens/tokens.json').read_text(encoding='utf-8-sig'))['core']['color']
    for key, value in [('brand700', '#17614F'), ('cream', '#FAF8F3'), ('ink', '#17312D'), ('brand050', '#EBF4F0')]:
        check(palette[key] == value, f'Approved palette changed: {key}')
    planned_tests = load('backlog/Planned_Story_Tests.csv')
    check(len(planned_tests) == 3528, 'Unexpected planned scenario count')

    files = [p for p in ROOT.rglob('*') if p.is_file()]
    versioned = [p.relative_to(ROOT).as_posix() for p in files if re.search(r'v5', p.relative_to(ROOT).as_posix(), re.I)]
    check(not versioned, f'Versioned active paths: {versioned[:10]}')
    broken_links = []
    for path in files:
        if path.suffix != '.md':
            continue
        text = path.read_text(encoding='utf-8-sig')
        for match in re.finditer(r'\]\(([^)]+)\)', text):
            target = match[1].split('#')[0].strip('<>')
            if not target or re.match(r'[a-z]+:', target, re.I) or any(x in target for x in ['*', '{', '<', '>']):
                continue
            if not (path.parent / target).exists() and not (ROOT / target).exists():
                broken_links.append(f'{path.relative_to(ROOT)} -> {target}')
    check(not broken_links, f'Broken Markdown links: {broken_links[:20]}')

    if not errors:
        for kind, filename in [('Story', 'stories'), ('Task', 'tasks'), ('Epic', 'epics')]:
            save_view(f'backlog/{filename}.csv', [r for r in rows if r['Issue Type'] == kind], list(rows[0]))
        epic_ids = {r['Story ID'] for r in rows if r['Issue Type'] == 'Epic'}
        diagram = ['flowchart TD']
        for row in rows:
            if row['Story ID'] in epic_ids:
                label = (row['Story ID'] + ': ' + row['Title']).replace('"', "'")
                diagram.append(f'  {row["Story ID"].replace("-", "_")}["{label}"]')
        for child, parent in edges:
            if child in epic_ids and parent in epic_ids:
                diagram.append(f'  {parent.replace("-", "_")} --> {child.replace("-", "_")}')
        (ROOT / 'graphs/EPIC_DEPENDENCIES.mmd').write_text('\n'.join(diagram) + '\n', encoding='utf-8')

    report = {
        'review_date': '2026-11-03',
        'command': 'python scripts/validate_project.py',
        'status': 'FAIL' if errors else 'PASS',
        'issues': len(rows), 'epics': counts['Epic'], 'stories': counts['Story'], 'tasks': counts['Task'],
        'hard_dependencies': len(edges), 'acyclic': visited == len(rows),
        'screens': len(screens), 'field_bindings': len(bindings),
        'planned_story_scenarios': len(planned_tests),
        'implementation_statuses': dict(Counter(r['Status'] for r in rows)),
        'versioned_active_paths': versioned, 'errors': errors,
        'application_tests_executed': 0, 'human_gates_approved_by_this_check': 0,
        'missing_epic_briefs_in_supplied_baseline': [r['Story ID'] for r in rows if r['Issue Type'] == 'Epic' and not r['Agent Package']],
        'limitations': ['Planning structure only; no runtime, source-rights, staffing or launch approval.',
                        'Real implementation checkout/branch/SHA remains unresolved.',
                        'Free-only gate applicability, contract state mapping and D01-D08 decisions require human resolution.']
    }
    output = ROOT / 'validation/PROJECT_VALIDATION_REPORT.json'
    output.write_text(json.dumps(report, indent=2) + '\n', encoding='utf-8')
    print(f'{report["status"]}: {len(rows)} issues; {counts["Story"]} stories; {len(edges)} hard edges; {len(screens)} screens; {len(bindings)} field bindings; {len(errors)} errors. Planning integrity only.')
    for error in errors:
        print('ERROR:', error)
    return bool(errors)


if __name__ == '__main__':
    sys.exit(main())
