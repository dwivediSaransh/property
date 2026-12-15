# Coding agent execution package — MHP-0188

**Load only this file, `CONTEXT.md`, `TESTS.md` and the referenced story.** Avoid loading the entire 306-story backlog into a small context model.

## Assignment
**Title:** Write incident response escalation map
**Epic:** EP-37 | **Wave:** 68 | **Sprint:** S12 | **Status:** Not Started
**Owner:** Product or Tech Lead | **Budget:** 50 minutes total (25 min implementation, 25 min test/review)

**Hard predecessors:** `MHP-0186`
**Entry gate:** G09 (human approval required if applicable)
**External decision:** Legal, security, operations and release owners must explicitly approve launch

## Stop/go checks — before editing
1. Fetch current branch and HEAD SHA. Confirm target path and repo architecture; remote and local code may differ.
2. Check every predecessor's Done evidence in `backlog/stories.csv`; if not satisfied, STOP and report Blocked.
3. Check `governance/stage_gates.csv` for approved entry gate. Pending gate means STOP.
4. Check access rights/legal privacy constraints relevant to this artifact. Do not invent official APIs.

## Exact work instruction
**Target path:** `docs/release/INCIDENT_ESCALATION.md` (planned only)
**Success:** Map identifies security, legal, operations and engineering on-call.
**Failure case:** Reject unassigned severity-one incident.

1. Inspect canonical product/legal/architecture decisions and locate `docs/release/INCIDENT_ESCALATION.md` (create it only if absent).
2. Draft the narrow deliverable with named reviewer, assumptions, traceability and explicit approval state.
3. Confirm it captures this observable result: Map identifies security, legal, operations and engineering on-call.
4. Add a rejection checklist: Reject unassigned severity-one incident.
5. Obtain review evidence or mark Pending; never claim human/legal approval without actual signoff.

## What to return
- Summary of change, list of files actually modified, branch/commit SHA.
- Test IDs T-MHP-0188-POS, T-MHP-0188-NEG, T-MHP-0188-AUTH with command and observed results.
- AC checklist (pass/fail with evidence), unresolved gaps, rollback note.
- If blocked, do not bypass dependencies or gate; record the blocker in CSV and stop.

**Story spec:** [`stories/MHP-0188.md`](../../stories/MHP-0188.md).

## V3 launch-readiness contract addendum
- **Target:** `docs/release/INCIDENT_ESCALATION.md` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Write incident response escalation map (inspect repo and approved contract).`.
- **Output:** `Map identifies security, legal, operations and engineering on-call`.
- **Risk:** Legal, security, operations and release owners must explicitly approve launch
- **Strong acceptance:** AC1 Given a correctly authorized actor and valid prerequisites, when write incident response escalation map is executed, then map identifies security, legal, operations and engineering on-call | AC2 Given invalid or contradictory input, when the operation is attempted, then reject unassigned severity-one incident | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in docs/release/INCIDENT_ESCALATION.md is covered by a focused passing positive, negative and access-control/review test with attached evidence
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
