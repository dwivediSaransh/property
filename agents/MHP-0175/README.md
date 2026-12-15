# Coding agent execution package — MHP-0175

**Load only this file, `CONTEXT.md`, `TESTS.md` and the referenced story.** Avoid loading the entire 306-story backlog into a small context model.

## Assignment
**Title:** Generate client contract validation workflow
**Epic:** EP-34 | **Wave:** 20 | **Sprint:** S04 | **Status:** Not Started
**Owner:** Platform Engineer | **Budget:** 50 minutes total (25 min implementation, 25 min test/review)

**Hard predecessors:** `MHP-0174`
**Entry gate:** G02 (human approval required if applicable)
**External decision:** None specifically identified; verify runtime permissions

## Stop/go checks — before editing
1. Fetch current branch and HEAD SHA. Confirm target path and repo architecture; remote and local code may differ.
2. Check every predecessor's Done evidence in `backlog/stories.csv`; if not satisfied, STOP and report Blocked.
3. Check `governance/stage_gates.csv` for approved entry gate. Pending gate means STOP.
4. Check access rights/legal privacy constraints relevant to this artifact. Do not invent official APIs.

## Exact work instruction
**Target path:** `.github/workflows/graphql-contract.yml` (planned only)
**Success:** CI detects breaking schema and generated client type drift.
**Failure case:** Reject unreviewed breaking GraphQL field deletion.

1. Examine existing pipeline/provider configuration; do not provision production resources.
2. Make a minimal non-secret configuration in `.github/workflows/graphql-contract.yml` with pinned tool/runtime versions.
3. Validate successful expected behavior: CI detects breaking schema and generated client type drift.
4. Add a fail-safe check: Reject unreviewed breaking GraphQL field deletion.
5. Document dry-run steps, required permissions, owner and rollback; run local/schema validation where available.

## What to return
- Summary of change, list of files actually modified, branch/commit SHA.
- Test IDs T-MHP-0175-POS, T-MHP-0175-NEG, T-MHP-0175-AUTH with command and observed results.
- AC checklist (pass/fail with evidence), unresolved gaps, rollback note.
- If blocked, do not bypass dependencies or gate; record the blocker in CSV and stop.

**Story spec:** [`stories/MHP-0175.md`](../../stories/MHP-0175.md).


## V2 product regression — 2026-10-30
Schema drift check must fail if web and native generated clients disagree on enum/units/verification statuses.

- `REG-MHP-0175-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0175-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 launch-readiness contract addendum
- **Target:** `.github/workflows/graphql-contract.yml` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Generate client contract validation workflow (inspect repo and approved contract).`.
- **Output:** `CI detects breaking schema and generated client type drift`.
- **Risk:** No implementation evidence; validate against real repository before editing | Updated regression tests not executed
- **Strong acceptance:** AC1 Given a correctly authorized actor and valid prerequisites, when generate client contract validation workflow is executed, then cI detects breaking schema and generated client type drift | AC2 Given invalid or contradictory input, when the operation is attempted, then reject unreviewed breaking GraphQL field deletion | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in .github/workflows/graphql-contract.yml is covered by a focused passing positive, negative and access-control/review test with attached evidence; AC5 (marketplace regression): Schema drift check must fail if web and native generated clients disagree on enum/units/verification statuses.
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
