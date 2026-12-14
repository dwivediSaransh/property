# Coding agent execution package — MHP-0178

**Load only this file, `CONTEXT.md`, `TESTS.md` and the referenced story.** Avoid loading the entire 306-story backlog into a small context model.

## Assignment
**Title:** Add GraphQL authorization regression suite
**Epic:** EP-35 | **Wave:** 22 | **Sprint:** S04 | **Status:** Not Started
**Owner:** QA Engineer | **Budget:** 50 minutes total (25 min implementation, 25 min test/review)

**Hard predecessors:** `MHP-0176`
**Entry gate:** G02 (human approval required if applicable)
**External decision:** None specifically identified; verify runtime permissions

## Stop/go checks — before editing
1. Fetch current branch and HEAD SHA. Confirm target path and repo architecture; remote and local code may differ.
2. Check every predecessor's Done evidence in `backlog/stories.csv`; if not satisfied, STOP and report Blocked.
3. Check `governance/stage_gates.csv` for approved entry gate. Pending gate means STOP.
4. Check access rights/legal privacy constraints relevant to this artifact. Do not invent official APIs.

## Exact work instruction
**Target path:** `tests/GraphQL/GraphQLAuthRegressionTests.cs` (planned only)
**Success:** Tests assert protected queries and mutations reject unauthorized actors.
**Failure case:** Reject cross-owner read access.

1. Inspect test framework and existing synthetic fixture conventions.
2. Implement a focused test/fixture in `tests/GraphQL/GraphQLAuthRegressionTests.cs` without live private data.
3. Positive test asserts: Tests assert protected queries and mutations reject unauthorized actors.
4. Negative test asserts: Reject cross-owner read access.
5. Run affected suite, capture command and output, and keep regression tests deterministic.

## What to return
- Summary of change, list of files actually modified, branch/commit SHA.
- Test IDs T-MHP-0178-POS, T-MHP-0178-NEG, T-MHP-0178-AUTH with command and observed results.
- AC checklist (pass/fail with evidence), unresolved gaps, rollback note.
- If blocked, do not bypass dependencies or gate; record the blocker in CSV and stop.

**Story spec:** [`stories/MHP-0178.md`](../../stories/MHP-0178.md).


## V2 product regression — 2026-10-30
Regression covers role leakage, hidden documents, seller authority expiry, duplicate lead and mass assignment.

- `REG-MHP-0178-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0178-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 launch-readiness contract addendum
- **Target:** `tests/GraphQL/GraphQLAuthRegressionTests.cs` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Add GraphQL authorization regression suite (inspect repo and approved contract).`.
- **Output:** `Tests assert protected queries and mutations reject unauthorized actors`.
- **Risk:** No implementation evidence; validate against real repository before editing | Updated regression tests not executed; V3 executable cross-layer and retry regression not yet run
- **Strong acceptance:** AC1 Given a correctly authorized actor and valid prerequisites, when add graphql authorization regression suite is executed, then tests assert protected queries and mutations reject unauthorized actors | AC2 Given invalid or contradictory input, when the operation is attempted, then reject cross-owner read access | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in tests/GraphQL/GraphQLAuthRegressionTests.cs is covered by a focused passing positive, negative and access-control/review test with attached evidence; AC5 (marketplace regression): Regression covers role leakage, hidden documents, seller authority expiry, duplicate lead and mass assignment. AC6-V3: Integration contract must be exercised against typed consumer or fake external source; assert unavailable and access-denied states on web/native as applicable. AC7-V3: no unapproved government feed or unsupported verified/title/litigation claim; record actual proof before Done.
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
