# Coding agent execution package — MHP-0171

**Load only this file, `CONTEXT.md`, `TESTS.md` and the referenced story.** Avoid loading the entire 306-story backlog into a small context model.

## Assignment
**Title:** Define GraphQL query/mutation naming spec
**Epic:** EP-34 | **Wave:** 17 | **Sprint:** S03 | **Status:** Not Started
**Owner:** Product or Tech Lead | **Budget:** 50 minutes total (25 min implementation, 25 min test/review)

**Hard predecessors:** `MHP-0015`, `MHP-0025`, `MHP-0030`
**Entry gate:** G02 (human approval required if applicable)
**External decision:** None specifically identified; verify runtime permissions

## Stop/go checks — before editing
1. Fetch current branch and HEAD SHA. Confirm target path and repo architecture; remote and local code may differ.
2. Check every predecessor's Done evidence in `backlog/stories.csv`; if not satisfied, STOP and report Blocked.
3. Check `governance/stage_gates.csv` for approved entry gate. Pending gate means STOP.
4. Check access rights/legal privacy constraints relevant to this artifact. Do not invent official APIs.

## Exact work instruction
**Target path:** `docs/architecture/GRAPHQL_CONVENTIONS.md` (planned only)
**Success:** Schema conventions define ownership, cursor pagination, errors and deprecations.
**Failure case:** Reject ambiguous input/output naming.

1. Inspect canonical product/legal/architecture decisions and locate `docs/architecture/GRAPHQL_CONVENTIONS.md` (create it only if absent).
2. Draft the narrow deliverable with named reviewer, assumptions, traceability and explicit approval state.
3. Confirm it captures this observable result: Schema conventions define ownership, cursor pagination, errors and deprecations.
4. Add a rejection checklist: Reject ambiguous input/output naming.
5. Obtain review evidence or mark Pending; never claim human/legal approval without actual signoff.

## What to return
- Summary of change, list of files actually modified, branch/commit SHA.
- Test IDs T-MHP-0171-POS, T-MHP-0171-NEG, T-MHP-0171-AUTH with command and observed results.
- AC checklist (pass/fail with evidence), unresolved gaps, rollback note.
- If blocked, do not bypass dependencies or gate; record the blocker in CSV and stop.

**Story spec:** [`stories/MHP-0171.md`](../../stories/MHP-0171.md).


## V2 product regression — 2026-10-30
Define client-shared typed GraphQL contracts for search, verification snapshot, market aggregate and contact workflow.

- `REG-MHP-0171-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0171-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 launch-readiness contract addendum
- **Target:** `docs/architecture/GRAPHQL_CONVENTIONS.md` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Define GraphQL query/mutation naming spec (inspect repo and approved contract).`.
- **Output:** `Schema conventions define ownership, cursor pagination, errors and deprecations`.
- **Risk:** No implementation evidence; validate against real repository before editing | Updated regression tests not executed
- **Strong acceptance:** AC1 Given a correctly authorized actor and valid prerequisites, when define graphql query/mutation naming spec is executed, then schema conventions define ownership, cursor pagination, errors and deprecations | AC2 Given invalid or contradictory input, when the operation is attempted, then reject ambiguous input/output naming | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in docs/architecture/GRAPHQL_CONVENTIONS.md is covered by a focused passing positive, negative and access-control/review test with attached evidence; AC5 (marketplace regression): Define client-shared typed GraphQL contracts for search, verification snapshot, market aggregate and contact workflow.
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
