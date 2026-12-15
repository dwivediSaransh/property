# CSV data dictionary and controls

The first 17 columns in `backlog/MASTER_ISSUES.csv`, `stories.csv`, `epics.csv` and `tasks.csv` are, in order:

`Story ID,Sprint,Epic,Title,Priority,Owner,Layer,Agent Package,Status,Dependencies,User Story,Scope Summary,Acceptance Criteria,Files Changed,What Was Verified,Known Gaps,Notes`

- **Story ID:** unique issue identifier; `EP-*` epic; `MHP-*` story; `MHT-*` task. Never reuse IDs.
- **Sprint:** planned grouping; not evidence that prerequisites are Done.
- **Epic:** exact parent epic ID.
- **Priority:** P0 blocks launch scope, P1 important, P2 optional/post-pilot.
- **Owner:** accountable role; not a named person who has accepted the assignment.
- **Layer:** implementation workstream.
- **Agent Package:** repo-relative path to existing Markdown capsule for issue, or epic brief.
- **Status:** Not Started / In Progress / Blocked / In Review / Done (default Not Started).
- **Dependencies:** `;`-delimited **hard** issue ID list, no implicit dependencies.
- **User Story:** beneficiary/purpose statement.
- **Scope Summary:** isolated expected deliverable.
- **Acceptance Criteria:** AC1-AC4 obligations for stories; must be demonstrated, not assumed.
- **Files Changed:** actual repository changes (starts None — not implemented).
- **What Was Verified:** actual tests/signoff with proof (starts Not verified).
- **Known Gaps:** access uncertainties, source approvals, missing QA or environment.
- **Notes:** wave, gate, review and status information.
- **Issue Type:** Epic, Story or Task.
- **Parent:** epic ID for story, story ID for task.
- **Execution Wave:** dependency-sorted unit; every story dependency must have strictly smaller wave.
- **Entry Gate:** preceding approved gate required to start execution (except NONE).
- **Ready to Start:** inherited planning snapshot, not authorization. Review predecessor evidence, human gates and external prerequisites after each status change. The structural validator does not compute human approval or mark stories READY.
- **Blockers:** outstanding approvals, environment and legal access decisions.
- **Planned File Paths:** anticipated target; NOT the same as Files Changed.
- **Test Cases:** machine-readable IDs linked to story acceptance.
- **Estimate Minutes:** story execution timebox of at most 60 minutes; child task estimates are not dates or approval lead times. Split unexpected scope before execution.
- **Release / DoR / DoD:** release train and definition-of-ready/done.

Import CSV as UTF-8; fields are quoted as necessary and the header BOM improves Excel interoperability.

Only `backlog/MASTER_ISSUES.csv` is editable authority. `backlog/stories.csv`, `tasks.csv` and `epics.csv` are generated complete views. `backlog/DEPENDENCIES.csv` must contain exactly the master hard edges. Capsule columns `AgentOps`, `Pseudocode`, `Tests`, `Handoff`, `Microtasks` and `Assignment Prompt` link to the current per-story files without version suffixes. Historical Sprint/Release labels remain context; `docs/PROJECT_PLAN.md` describes the proposed release stages without waiving existing gates.
