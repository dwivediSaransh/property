# Coding agent execution package — MHP-0176

**Load only this file, `CONTEXT.md`, `TESTS.md` and the referenced story.** Avoid loading the entire 306-story backlog into a small context model.

## Assignment
**Title:** Create isolated integration test host
**Epic:** EP-35 | **Wave:** 21 | **Sprint:** S04 | **Status:** Not Started
**Owner:** QA Engineer | **Budget:** 50 minutes total (25 min implementation, 25 min test/review)

**Hard predecessors:** `MHP-0015`, `MHP-0020`, `MHP-0175`
**Entry gate:** G02 (human approval required if applicable)
**External decision:** None specifically identified; verify runtime permissions

## Stop/go checks — before editing
1. Fetch current branch and HEAD SHA. Confirm target path and repo architecture; remote and local code may differ.
2. Check every predecessor's Done evidence in `backlog/stories.csv`; if not satisfied, STOP and report Blocked.
3. Check `governance/stage_gates.csv` for approved entry gate. Pending gate means STOP.
4. Check access rights/legal privacy constraints relevant to this artifact. Do not invent official APIs.

## Exact work instruction
**Target path:** `tests/Infrastructure/ApiTestHost.cs` (planned only)
**Success:** Test host provisions disposable database and auth fixtures.
**Failure case:** Reject test pointing to production database.

1. Inspect test framework and existing synthetic fixture conventions.
2. Implement a focused test/fixture in `tests/Infrastructure/ApiTestHost.cs` without live private data.
3. Positive test asserts: Test host provisions disposable database and auth fixtures.
4. Negative test asserts: Reject test pointing to production database.
5. Run affected suite, capture command and output, and keep regression tests deterministic.

## What to return
- Summary of change, list of files actually modified, branch/commit SHA.
- Test IDs T-MHP-0176-POS, T-MHP-0176-NEG, T-MHP-0176-AUTH with command and observed results.
- AC checklist (pass/fail with evidence), unresolved gaps, rollback note.
- If blocked, do not bypass dependencies or gate; record the blocker in CSV and stop.

**Story spec:** [`stories/MHP-0176.md`](../../stories/MHP-0176.md).

## V3 launch-readiness contract addendum
- **Target:** `tests/Infrastructure/ApiTestHost.cs` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Create isolated integration test host (inspect repo and approved contract).`.
- **Output:** `Test host provisions disposable database and auth fixtures`.
- **Risk:** No implementation evidence; validate against real repository before editing
- **Strong acceptance:** AC1 Given a correctly authorized actor and valid prerequisites, when create isolated integration test host is executed, then test host provisions disposable database and auth fixtures | AC2 Given invalid or contradictory input, when the operation is attempted, then reject test pointing to production database | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in tests/Infrastructure/ApiTestHost.cs is covered by a focused passing positive, negative and access-control/review test with attached evidence
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
