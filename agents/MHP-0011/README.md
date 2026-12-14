# Coding agent execution package — MHP-0011

**Load only this file, `CONTEXT.md`, `TESTS.md` and the referenced story.** Avoid loading the entire 306-story backlog into a small context model.

## Assignment
**Title:** Document architecture decision record
**Epic:** EP-02 | **Wave:** 5 | **Sprint:** S01 | **Status:** Not Started
**Owner:** Product or Tech Lead | **Budget:** 50 minutes total (25 min implementation, 25 min test/review)

**Hard predecessors:** `MHP-0005`
**Entry gate:** G00 (human approval required if applicable)
**External decision:** None specifically identified; verify runtime permissions

## Stop/go checks — before editing
1. Fetch current branch and HEAD SHA. Confirm target path and repo architecture; remote and local code may differ.
2. Check every predecessor's Done evidence in `backlog/stories.csv`; if not satisfied, STOP and report Blocked.
3. Check `governance/stage_gates.csv` for approved entry gate. Pending gate means STOP.
4. Check access rights/legal privacy constraints relevant to this artifact. Do not invent official APIs.

## Exact work instruction
**Target path:** `docs/architecture/ADR-001-MODULAR-MONOLITH.md` (planned only)
**Success:** ADR defines Next.js, React Native, ASP.NET Core, Hot Chocolate and Azure SQL rationale.
**Failure case:** Reject unexplained service splitting.

1. Inspect canonical product/legal/architecture decisions and locate `docs/architecture/ADR-001-MODULAR-MONOLITH.md` (create it only if absent).
2. Draft the narrow deliverable with named reviewer, assumptions, traceability and explicit approval state.
3. Confirm it captures this observable result: ADR defines Next.js, React Native, ASP.NET Core, Hot Chocolate and Azure SQL rationale.
4. Add a rejection checklist: Reject unexplained service splitting.
5. Obtain review evidence or mark Pending; never claim human/legal approval without actual signoff.

## What to return
- Summary of change, list of files actually modified, branch/commit SHA.
- Test IDs T-MHP-0011-POS, T-MHP-0011-NEG, T-MHP-0011-AUTH with command and observed results.
- AC checklist (pass/fail with evidence), unresolved gaps, rollback note.
- If blocked, do not bypass dependencies or gate; record the blocker in CSV and stop.

**Story spec:** [`stories/MHP-0011.md`](../../stories/MHP-0011.md).

## V3 launch-readiness contract addendum
- **Target:** `docs/architecture/ADR-001-MODULAR-MONOLITH.md` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Document architecture decision record (inspect repo and approved contract).`.
- **Output:** `ADR defines Next.js, React Native, ASP.NET Core, Hot Chocolate and Azure SQL rationale`.
- **Risk:** No implementation evidence; validate against real repository before editing
- **Strong acceptance:** AC1 Given a correctly authorized actor and valid prerequisites, when document architecture decision record is executed, then aDR defines Next.js, React Native, ASP.NET Core, Hot Chocolate and Azure SQL rationale | AC2 Given invalid or contradictory input, when the operation is attempted, then reject unexplained service splitting | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in docs/architecture/ADR-001-MODULAR-MONOLITH.md is covered by a focused passing positive, negative and access-control/review test with attached evidence
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
