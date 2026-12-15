# Dependencies, readiness and scheduling

`../backlog/MASTER_ISSUES.csv` owns issue scope and hard predecessors. `../backlog/DEPENDENCIES.csv` must match it. Story/task/epic files are generated views. Sprint and release labels preserve historical planning context; they are not calendar commitments or readiness evidence. See `PROJECT_PLAN.md` for the proposed product stages.

A story is READY only with reviewed Done predecessors, applicable human-approved entry gates, resolved external prerequisites and contracts reconciled with the real repository. Stop on blockers. A topological order alone does not approve a task. No status or gate advances during documentation consolidation.

Execute one story of at most 60 minutes. Scope that cannot fit must be split with reviewed child tasks before execution. Add newly discovered hard edges explicitly, validate graph integrity and obtain approval for any release/gate rebaseline. Parallel work needs independent approved prerequisites and stable shared contracts.

Run `python scripts/validate_project.py` after planning changes. It validates planning structure and refreshes derived views; it never computes human approval or treats an issue as implementation-ready.
