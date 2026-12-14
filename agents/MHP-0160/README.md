# Coding agent execution package — MHP-0160

**Load only this file, `CONTEXT.md`, `TESTS.md` and the referenced story.** Avoid loading the entire 306-story backlog into a small context model.

## Assignment
**Title:** Create retention deletion integration tests
**Epic:** EP-31 | **Wave:** 28 | **Sprint:** S05 | **Status:** Not Started
**Owner:** QA Engineer | **Budget:** 50 minutes total (25 min implementation, 25 min test/review)

**Hard predecessors:** `MHP-0159`
**Entry gate:** G08 (human approval required if applicable)
**External decision:** Security review, DPA, privacy policy and external assessment prior to release

## Stop/go checks — before editing
1. Fetch current branch and HEAD SHA. Confirm target path and repo architecture; remote and local code may differ.
2. Check every predecessor's Done evidence in `backlog/stories.csv`; if not satisfied, STOP and report Blocked.
3. Check `governance/stage_gates.csv` for approved entry gate. Pending gate means STOP.
4. Check access rights/legal privacy constraints relevant to this artifact. Do not invent official APIs.

## Exact work instruction
**Target path:** `tests/Privacy/RetentionAndHoldTests.cs` (planned only)
**Success:** Tests cover retention windows, holds and deletion request outcomes.
**Failure case:** Reject deleting held evidence or retaining past authorized period.

1. Inspect test framework and existing synthetic fixture conventions.
2. Implement a focused test/fixture in `tests/Privacy/RetentionAndHoldTests.cs` without live private data.
3. Positive test asserts: Tests cover retention windows, holds and deletion request outcomes.
4. Negative test asserts: Reject deleting held evidence or retaining past authorized period.
5. Run affected suite, capture command and output, and keep regression tests deterministic.

## What to return
- Summary of change, list of files actually modified, branch/commit SHA.
- Test IDs T-MHP-0160-POS, T-MHP-0160-NEG, T-MHP-0160-AUTH with command and observed results.
- AC checklist (pass/fail with evidence), unresolved gaps, rollback note.
- If blocked, do not bypass dependencies or gate; record the blocker in CSV and stop.

**Story spec:** [`stories/MHP-0160.md`](../../stories/MHP-0160.md).

## V3 launch-readiness contract addendum
- **Target:** `tests/Privacy/RetentionAndHoldTests.cs` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Create retention deletion integration tests (inspect repo and approved contract).`.
- **Output:** `Tests cover retention windows, holds and deletion request outcomes`.
- **Risk:** Security review, DPA, privacy policy and external assessment prior to release
- **Strong acceptance:** AC1 Given a correctly authorized actor and valid prerequisites, when create retention deletion integration tests is executed, then tests cover retention windows, holds and deletion request outcomes | AC2 Given invalid or contradictory input, when the operation is attempted, then reject deleting held evidence or retaining past authorized period | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in tests/Privacy/RetentionAndHoldTests.cs is covered by a focused passing positive, negative and access-control/review test with attached evidence
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
