# Coding agent execution package — MHP-0190

**Load only this file, `CONTEXT.md`, `TESTS.md` and the referenced story.** Avoid loading the entire 306-story backlog into a small context model.

## Assignment
**Title:** Prepare release verification scorecard
**Epic:** EP-37 | **Wave:** 70 | **Sprint:** S12 | **Status:** Not Started
**Owner:** Product or Tech Lead | **Budget:** 50 minutes total (25 min implementation, 25 min test/review)

**Hard predecessors:** `MHP-0189`
**Entry gate:** G09 (human approval required if applicable)
**External decision:** Legal, security, operations and release owners must explicitly approve launch

## Stop/go checks — before editing
1. Fetch current branch and HEAD SHA. Confirm target path and repo architecture; remote and local code may differ.
2. Check every predecessor's Done evidence in `backlog/stories.csv`; if not satisfied, STOP and report Blocked.
3. Check `governance/stage_gates.csv` for approved entry gate. Pending gate means STOP.
4. Check access rights/legal privacy constraints relevant to this artifact. Do not invent official APIs.

## Exact work instruction
**Target path:** `docs/release/RELEASE_SCORECARD.md` (planned only)
**Success:** Scorecard references all critical tests, legal approvals and rollback drills.
**Failure case:** Reject release labeled approved without signed G10 evidence.

1. Inspect canonical product/legal/architecture decisions and locate `docs/release/RELEASE_SCORECARD.md` (create it only if absent).
2. Draft the narrow deliverable with named reviewer, assumptions, traceability and explicit approval state.
3. Confirm it captures this observable result: Scorecard references all critical tests, legal approvals and rollback drills.
4. Add a rejection checklist: Reject release labeled approved without signed G10 evidence.
5. Obtain review evidence or mark Pending; never claim human/legal approval without actual signoff.

## What to return
- Summary of change, list of files actually modified, branch/commit SHA.
- Test IDs T-MHP-0190-POS, T-MHP-0190-NEG, T-MHP-0190-AUTH with command and observed results.
- AC checklist (pass/fail with evidence), unresolved gaps, rollback note.
- If blocked, do not bypass dependencies or gate; record the blocker in CSV and stop.

**Story spec:** [`stories/MHP-0190.md`](../../stories/MHP-0190.md).

## V3 launch-readiness contract addendum
- **Target:** `docs/release/RELEASE_SCORECARD.md` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Prepare release verification scorecard (inspect repo and approved contract).`.
- **Output:** `Scorecard references all critical tests, legal approvals and rollback drills`.
- **Risk:** Legal, security, operations and release owners must explicitly approve launch; V3 executable cross-layer and retry regression not yet run
- **Strong acceptance:** AC1 Given a correctly authorized actor and valid prerequisites, when prepare release verification scorecard is executed, then scorecard references all critical tests, legal approvals and rollback drills | AC2 Given invalid or contradictory input, when the operation is attempted, then reject release labeled approved without signed G10 evidence | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in docs/release/RELEASE_SCORECARD.md is covered by a focused passing positive, negative and access-control/review test with attached evidence AC6-V3: Integration contract must be exercised against typed consumer or fake external source; assert unavailable and access-denied states on web/native as applicable. AC7-V3: no unapproved government feed or unsupported verified/title/litigation claim; record actual proof before Done.
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
