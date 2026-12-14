# Coding agent execution package — MHP-0189

**Load only this file, `CONTEXT.md`, `TESTS.md` and the referenced story.** Avoid loading the entire 306-story backlog into a small context model.

## Assignment
**Title:** Define district rollout eligibility rubric
**Epic:** EP-37 | **Wave:** 69 | **Sprint:** S12 | **Status:** Not Started
**Owner:** Product or Tech Lead | **Budget:** 50 minutes total (25 min implementation, 25 min test/review)

**Hard predecessors:** `MHP-0187`, `MHP-0188`
**Entry gate:** G09 (human approval required if applicable)
**External decision:** Legal, security, operations and release owners must explicitly approve launch

## Stop/go checks — before editing
1. Fetch current branch and HEAD SHA. Confirm target path and repo architecture; remote and local code may differ.
2. Check every predecessor's Done evidence in `backlog/stories.csv`; if not satisfied, STOP and report Blocked.
3. Check `governance/stage_gates.csv` for approved entry gate. Pending gate means STOP.
4. Check access rights/legal privacy constraints relevant to this artifact. Do not invent official APIs.

## Exact work instruction
**Target path:** `docs/release/DISTRICT_ROLLOUT_RULES.md` (planned only)
**Success:** Rubric considers source coverage, reviewer capacity and geography quality.
**Failure case:** Reject new district enabled solely by listing volume.

1. Inspect canonical product/legal/architecture decisions and locate `docs/release/DISTRICT_ROLLOUT_RULES.md` (create it only if absent).
2. Draft the narrow deliverable with named reviewer, assumptions, traceability and explicit approval state.
3. Confirm it captures this observable result: Rubric considers source coverage, reviewer capacity and geography quality.
4. Add a rejection checklist: Reject new district enabled solely by listing volume.
5. Obtain review evidence or mark Pending; never claim human/legal approval without actual signoff.

## What to return
- Summary of change, list of files actually modified, branch/commit SHA.
- Test IDs T-MHP-0189-POS, T-MHP-0189-NEG, T-MHP-0189-AUTH with command and observed results.
- AC checklist (pass/fail with evidence), unresolved gaps, rollback note.
- If blocked, do not bypass dependencies or gate; record the blocker in CSV and stop.

**Story spec:** [`stories/MHP-0189.md`](../../stories/MHP-0189.md).

## V3 launch-readiness contract addendum
- **Target:** `docs/release/DISTRICT_ROLLOUT_RULES.md` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Define district rollout eligibility rubric (inspect repo and approved contract).`.
- **Output:** `Rubric considers source coverage, reviewer capacity and geography quality`.
- **Risk:** Legal, security, operations and release owners must explicitly approve launch
- **Strong acceptance:** AC1 Given a correctly authorized actor and valid prerequisites, when define district rollout eligibility rubric is executed, then rubric considers source coverage, reviewer capacity and geography quality | AC2 Given invalid or contradictory input, when the operation is attempted, then reject new district enabled solely by listing volume | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in docs/release/DISTRICT_ROLLOUT_RULES.md is covered by a focused passing positive, negative and access-control/review test with attached evidence
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
