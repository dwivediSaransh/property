# Coding agent execution package — MHP-0186

**Load only this file, `CONTEXT.md`, `TESTS.md` and the referenced story.** Avoid loading the entire 306-story backlog into a small context model.

## Assignment
**Title:** Create production deployment checklist
**Epic:** EP-37 | **Wave:** 67 | **Sprint:** S12 | **Status:** Not Started
**Owner:** Product or Tech Lead | **Budget:** 50 minutes total (25 min implementation, 25 min test/review)

**Hard predecessors:** `MHP-0185`
**Entry gate:** G09 (human approval required if applicable)
**External decision:** Legal, security, operations and release owners must explicitly approve launch

## Stop/go checks — before editing
1. Fetch current branch and HEAD SHA. Confirm target path and repo architecture; remote and local code may differ.
2. Check every predecessor's Done evidence in `backlog/stories.csv`; if not satisfied, STOP and report Blocked.
3. Check `governance/stage_gates.csv` for approved entry gate. Pending gate means STOP.
4. Check access rights/legal privacy constraints relevant to this artifact. Do not invent official APIs.

## Exact work instruction
**Target path:** `docs/release/PRODUCTION_CHECKLIST.md` (planned only)
**Success:** Checklist includes secret rotation, backups, CI status and external approvals.
**Failure case:** Reject production deploy without owner signoff.

1. Inspect canonical product/legal/architecture decisions and locate `docs/release/PRODUCTION_CHECKLIST.md` (create it only if absent).
2. Draft the narrow deliverable with named reviewer, assumptions, traceability and explicit approval state.
3. Confirm it captures this observable result: Checklist includes secret rotation, backups, CI status and external approvals.
4. Add a rejection checklist: Reject production deploy without owner signoff.
5. Obtain review evidence or mark Pending; never claim human/legal approval without actual signoff.

## What to return
- Summary of change, list of files actually modified, branch/commit SHA.
- Test IDs T-MHP-0186-POS, T-MHP-0186-NEG, T-MHP-0186-AUTH with command and observed results.
- AC checklist (pass/fail with evidence), unresolved gaps, rollback note.
- If blocked, do not bypass dependencies or gate; record the blocker in CSV and stop.

**Story spec:** [`stories/MHP-0186.md`](../../stories/MHP-0186.md).

## V3 launch-readiness contract addendum
- **Target:** `docs/release/PRODUCTION_CHECKLIST.md` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Create production deployment checklist (inspect repo and approved contract).`.
- **Output:** `Checklist includes secret rotation, backups, CI status and external approvals`.
- **Risk:** Legal, security, operations and release owners must explicitly approve launch
- **Strong acceptance:** AC1 Given a correctly authorized actor and valid prerequisites, when create production deployment checklist is executed, then checklist includes secret rotation, backups, CI status and external approvals | AC2 Given invalid or contradictory input, when the operation is attempted, then reject production deploy without owner signoff | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in docs/release/PRODUCTION_CHECKLIST.md is covered by a focused passing positive, negative and access-control/review test with attached evidence
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
