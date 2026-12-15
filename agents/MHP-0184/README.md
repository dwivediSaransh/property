# Coding agent execution package — MHP-0184

**Load only this file, `CONTEXT.md`, `TESTS.md` and the referenced story.** Avoid loading the entire 306-story backlog into a small context model.

## Assignment
**Title:** Create pilot incident and feedback register
**Epic:** EP-36 | **Wave:** 51 | **Sprint:** S09 | **Status:** Not Started
**Owner:** Product or Tech Lead | **Budget:** 50 minutes total (25 min implementation, 25 min test/review)

**Hard predecessors:** `MHP-0182`, `MHP-0183`
**Entry gate:** G09 (human approval required if applicable)
**External decision:** Pilot seller consent, legal reviewer staff and training must be verified externally

## Stop/go checks — before editing
1. Fetch current branch and HEAD SHA. Confirm target path and repo architecture; remote and local code may differ.
2. Check every predecessor's Done evidence in `backlog/stories.csv`; if not satisfied, STOP and report Blocked.
3. Check `governance/stage_gates.csv` for approved entry gate. Pending gate means STOP.
4. Check access rights/legal privacy constraints relevant to this artifact. Do not invent official APIs.

## Exact work instruction
**Target path:** `docs/pilot/PILOT_INCIDENTS.csv` (planned only)
**Success:** Register tracks severity, owner, workaround and resolution evidence.
**Failure case:** Reject closing safety incident without owner review.

1. Inspect canonical product/legal/architecture decisions and locate `docs/pilot/PILOT_INCIDENTS.csv` (create it only if absent).
2. Draft the narrow deliverable with named reviewer, assumptions, traceability and explicit approval state.
3. Confirm it captures this observable result: Register tracks severity, owner, workaround and resolution evidence.
4. Add a rejection checklist: Reject closing safety incident without owner review.
5. Obtain review evidence or mark Pending; never claim human/legal approval without actual signoff.

## What to return
- Summary of change, list of files actually modified, branch/commit SHA.
- Test IDs T-MHP-0184-POS, T-MHP-0184-NEG, T-MHP-0184-AUTH with command and observed results.
- AC checklist (pass/fail with evidence), unresolved gaps, rollback note.
- If blocked, do not bypass dependencies or gate; record the blocker in CSV and stop.

**Story spec:** [`stories/MHP-0184.md`](../../stories/MHP-0184.md).

## V3 launch-readiness contract addendum
- **Target:** `docs/pilot/PILOT_INCIDENTS.csv` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Create pilot incident and feedback register (inspect repo and approved contract).`.
- **Output:** `Register tracks severity, owner, workaround and resolution evidence`.
- **Risk:** Pilot seller consent, legal reviewer staff and training must be verified externally
- **Strong acceptance:** AC1 Given a correctly authorized actor and valid prerequisites, when create pilot incident and feedback register is executed, then register tracks severity, owner, workaround and resolution evidence | AC2 Given invalid or contradictory input, when the operation is attempted, then reject closing safety incident without owner review | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in docs/pilot/PILOT_INCIDENTS.csv is covered by a focused passing positive, negative and access-control/review test with attached evidence
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
