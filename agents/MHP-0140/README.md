# Coding agent execution package — MHP-0140

**Load only this file, `CONTEXT.md`, `TESTS.md` and the referenced story.** Avoid loading the entire 306-story backlog into a small context model.

## Assignment
**Title:** Create audit-safe anomaly test fixtures
**Epic:** EP-27 | **Wave:** 48 | **Sprint:** S08 | **Status:** Not Started
**Owner:** QA Engineer | **Budget:** 50 minutes total (25 min implementation, 25 min test/review)

**Hard predecessors:** `MHP-0139`
**Entry gate:** G08 (human approval required if applicable)
**External decision:** None specifically identified; verify runtime permissions

## Stop/go checks — before editing
1. Fetch current branch and HEAD SHA. Confirm target path and repo architecture; remote and local code may differ.
2. Check every predecessor's Done evidence in `backlog/stories.csv`; if not satisfied, STOP and report Blocked.
3. Check `governance/stage_gates.csv` for approved entry gate. Pending gate means STOP.
4. Check access rights/legal privacy constraints relevant to this artifact. Do not invent official APIs.

## Exact work instruction
**Target path:** `tests/Risk/AnomalyFixtures.cs` (planned only)
**Success:** Fixtures cover mass duplicate uploads, identity reuse and false positives.
**Failure case:** Reject fixture containing live personal data.

1. Inspect test framework and existing synthetic fixture conventions.
2. Implement a focused test/fixture in `tests/Risk/AnomalyFixtures.cs` without live private data.
3. Positive test asserts: Fixtures cover mass duplicate uploads, identity reuse and false positives.
4. Negative test asserts: Reject fixture containing live personal data.
5. Run affected suite, capture command and output, and keep regression tests deterministic.

## What to return
- Summary of change, list of files actually modified, branch/commit SHA.
- Test IDs T-MHP-0140-POS, T-MHP-0140-NEG, T-MHP-0140-AUTH with command and observed results.
- AC checklist (pass/fail with evidence), unresolved gaps, rollback note.
- If blocked, do not bypass dependencies or gate; record the blocker in CSV and stop.

**Story spec:** [`stories/MHP-0140.md`](../../stories/MHP-0140.md).

## V3 launch-readiness contract addendum
- **Target:** `tests/Risk/AnomalyFixtures.cs` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Create audit-safe anomaly test fixtures (inspect repo and approved contract).`.
- **Output:** `Fixtures cover mass duplicate uploads, identity reuse and false positives`.
- **Risk:** No implementation evidence; validate against real repository before editing
- **Strong acceptance:** AC1 Given a correctly authorized actor and valid prerequisites, when create audit-safe anomaly test fixtures is executed, then fixtures cover mass duplicate uploads, identity reuse and false positives | AC2 Given invalid or contradictory input, when the operation is attempted, then reject fixture containing live personal data | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in tests/Risk/AnomalyFixtures.cs is covered by a focused passing positive, negative and access-control/review test with attached evidence
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
