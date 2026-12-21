> Reference snapshot retained after Property SaaS onboarding on 3 November 2026. The active canonical backlog is `C:/Projects/Coefficiant/apps/property/backlog/MASTER_ISSUES.csv`. Current build paths, automation and delivery rules are in `C:/Projects/Coefficiant/apps/property/docs/BUILD_PLAN.md` and that app's `AGENTS.md`. Do not edit this snapshot as a live ledger.

# Maharashtra Property & Land

Version 5 planning baseline, consolidated from the latest supplied revision (5.5). Reviewed 3 November 2026. This folder contains planning, contracts, synthetic fixtures, design and illustrative code. Application implementation and launch approval remain pending.

## Start here

1. [Project plan](docs/PROJECT_PLAN.md): delivery stages, scope, ownership, acceptance and unresolved decisions.
2. [Product requirements](docs/PRODUCT_REQUIREMENTS.md): customer promise and launch boundaries.
3. [Master backlog](backlog/MASTER_ISSUES.csv): the sole editable issue source, with 1,856 issues: 92 epics, 588 stories and 1,176 tasks. All remain Not Started.
4. [Operating rules](AGENTS.md): one approved story at a time; source rights and human gates are mandatory.
5. [Release acceptance](docs/RELEASE_ACCEPTANCE.md) and [gate register](governance/stage_gates.csv).

`backlog/stories.csv`, `tasks.csv` and `epics.csv` are generated views, never separate sources. `backlog/DEPENDENCIES.csv` records the same hard edges as the master. Dependency ordering is triage, not permission to implement. Unique methodology and regression records remain available; old cumulative snapshots have been removed.

## Design and contracts

49 screens, 98 desktop/mobile SVG wireframes, 369 UI field bindings. Open `design/wireframes/index.html` locally. The approved palette is evergreen `#17614F`, warm ivory `#FAF8F3`, deep ink `#17312D`, soft sage `#EBF4F0`. Brand name, logo and full UX still require review. Screen/API contracts remain proposed.

Current handoffs: `backlog/Screen_API_Contracts.csv`, `backlog/UI_API_Field_Bindings.csv`, `backlog/AgentOps_Audit.csv`, `quality/Integration_Tests.csv`, `backlog/Planned_Story_Tests.csv`, and `agents/MHP-XXXX/`. Test cases in those catalogs are planned, not executed app tests.

## Validate and maintain

Run `python scripts/validate_project.py`. This checks planning integrity and refreshes the issue views, dependency diagram and static report. It does not approve gates, validate official source rights or prove runtime behavior.

See [consolidation record](docs/CONSOLIDATION_REVIEW.md) and `validation/FILE_CHANGES.csv` for removed/renamed files and rollback details. Version information stays inside documentation; current filenames and directories are unversioned.


## Standalone Property API

See [API development runbook](docs/api/STANDALONE_RUNBOOK.md) for local API and contract-test setup. Existing planning remains intact.
