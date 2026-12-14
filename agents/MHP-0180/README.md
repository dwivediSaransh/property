# Coding agent execution package — MHP-0180

**Load only this file, `CONTEXT.md`, `TESTS.md` and the referenced story.** Avoid loading the entire 306-story backlog into a small context model.

## Assignment
**Title:** Create go/no-go test report template
**Epic:** EP-35 | **Wave:** 24 | **Sprint:** S04 | **Status:** Not Started
**Owner:** Product or Tech Lead | **Budget:** 50 minutes total (25 min implementation, 25 min test/review)

**Hard predecessors:** `MHP-0179`
**Entry gate:** G02 (human approval required if applicable)
**External decision:** None specifically identified; verify runtime permissions

## Stop/go checks — before editing
1. Fetch current branch and HEAD SHA. Confirm target path and repo architecture; remote and local code may differ.
2. Check every predecessor's Done evidence in `backlog/stories.csv`; if not satisfied, STOP and report Blocked.
3. Check `governance/stage_gates.csv` for approved entry gate. Pending gate means STOP.
4. Check access rights/legal privacy constraints relevant to this artifact. Do not invent official APIs.

## Exact work instruction
**Target path:** `docs/qa/RELEASE_TEST_REPORT.md` (planned only)
**Success:** Report records scenario, outcome, evidence, defects and owner.
**Failure case:** Reject release test approval with missing critical tests.

1. Inspect canonical product/legal/architecture decisions and locate `docs/qa/RELEASE_TEST_REPORT.md` (create it only if absent).
2. Draft the narrow deliverable with named reviewer, assumptions, traceability and explicit approval state.
3. Confirm it captures this observable result: Report records scenario, outcome, evidence, defects and owner.
4. Add a rejection checklist: Reject release test approval with missing critical tests.
5. Obtain review evidence or mark Pending; never claim human/legal approval without actual signoff.

## What to return
- Summary of change, list of files actually modified, branch/commit SHA.
- Test IDs T-MHP-0180-POS, T-MHP-0180-NEG, T-MHP-0180-AUTH with command and observed results.
- AC checklist (pass/fail with evidence), unresolved gaps, rollback note.
- If blocked, do not bypass dependencies or gate; record the blocker in CSV and stop.

**Story spec:** [`stories/MHP-0180.md`](../../stories/MHP-0180.md).


## V2 product regression — 2026-10-30
Go/no-go requires screenshots, accessibility, legal claims review, source-rights checklist, geospatial/privacy regression.

- `REG-MHP-0180-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0180-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 launch-readiness contract addendum
- **Target:** `docs/qa/RELEASE_TEST_REPORT.md` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Create go/no-go test report template (inspect repo and approved contract).`.
- **Output:** `Report records scenario, outcome, evidence, defects and owner`.
- **Risk:** No implementation evidence; validate against real repository before editing | Updated regression tests not executed
- **Strong acceptance:** AC1 Given a correctly authorized actor and valid prerequisites, when create go/no-go test report template is executed, then report records scenario, outcome, evidence, defects and owner | AC2 Given invalid or contradictory input, when the operation is attempted, then reject release test approval with missing critical tests | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in docs/qa/RELEASE_TEST_REPORT.md is covered by a focused passing positive, negative and access-control/review test with attached evidence; AC5 (marketplace regression): Go/no-go requires screenshots, accessibility, legal claims review, source-rights checklist, geospatial/privacy regression.
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
