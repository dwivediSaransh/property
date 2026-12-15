# Coding agent execution package — MHP-0156

**Load only this file, `CONTEXT.md`, `TESTS.md` and the referenced story.** Avoid loading the entire 306-story backlog into a small context model.

## Assignment
**Title:** Add cross-account authorization test matrix
**Epic:** EP-31 | **Wave:** 25 | **Sprint:** S05 | **Status:** Not Started
**Owner:** QA Engineer | **Budget:** 50 minutes total (25 min implementation, 25 min test/review)

**Hard predecessors:** `MHP-0030`, `MHP-0090`, `MHP-0155`
**Entry gate:** G08 (human approval required if applicable)
**External decision:** Security review, DPA, privacy policy and external assessment prior to release

## Stop/go checks — before editing
1. Fetch current branch and HEAD SHA. Confirm target path and repo architecture; remote and local code may differ.
2. Check every predecessor's Done evidence in `backlog/stories.csv`; if not satisfied, STOP and report Blocked.
3. Check `governance/stage_gates.csv` for approved entry gate. Pending gate means STOP.
4. Check access rights/legal privacy constraints relevant to this artifact. Do not invent official APIs.

## Exact work instruction
**Target path:** `tests/Security/ResourceAuthorizationTests.cs` (planned only)
**Success:** Tests prevent buyer, seller, reviewer and admin resource leakage.
**Failure case:** Reject access on changed object ID.

1. Inspect test framework and existing synthetic fixture conventions.
2. Implement a focused test/fixture in `tests/Security/ResourceAuthorizationTests.cs` without live private data.
3. Positive test asserts: Tests prevent buyer, seller, reviewer and admin resource leakage.
4. Negative test asserts: Reject access on changed object ID.
5. Run affected suite, capture command and output, and keep regression tests deterministic.

## What to return
- Summary of change, list of files actually modified, branch/commit SHA.
- Test IDs T-MHP-0156-POS, T-MHP-0156-NEG, T-MHP-0156-AUTH with command and observed results.
- AC checklist (pass/fail with evidence), unresolved gaps, rollback note.
- If blocked, do not bypass dependencies or gate; record the blocker in CSV and stop.

**Story spec:** [`stories/MHP-0156.md`](../../stories/MHP-0156.md).

## V3 launch-readiness contract addendum
- **Target:** `tests/Security/ResourceAuthorizationTests.cs` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Add cross-account authorization test matrix (inspect repo and approved contract).`.
- **Output:** `Tests prevent buyer, seller, reviewer and admin resource leakage`.
- **Risk:** Security review, DPA, privacy policy and external assessment prior to release
- **Strong acceptance:** AC1 Given a correctly authorized actor and valid prerequisites, when add cross-account authorization test matrix is executed, then tests prevent buyer, seller, reviewer and admin resource leakage | AC2 Given invalid or contradictory input, when the operation is attempted, then reject access on changed object ID | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in tests/Security/ResourceAuthorizationTests.cs is covered by a focused passing positive, negative and access-control/review test with attached evidence
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
