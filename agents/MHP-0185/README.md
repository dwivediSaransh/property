# Coding agent execution package — MHP-0185

**Load only this file, `CONTEXT.md`, `TESTS.md` and the referenced story.** Avoid loading the entire 306-story backlog into a small context model.

## Assignment
**Title:** Draft go/no-go evidence bundle
**Epic:** EP-36 | **Wave:** 66 | **Sprint:** S11 | **Status:** Not Started
**Owner:** Product or Tech Lead | **Budget:** 50 minutes total (25 min implementation, 25 min test/review)

**Hard predecessors:** `MHP-0184`
**Entry gate:** G09 (human approval required if applicable)
**External decision:** Pilot seller consent, legal reviewer staff and training must be verified externally

## Stop/go checks — before editing
1. Fetch current branch and HEAD SHA. Confirm target path and repo architecture; remote and local code may differ.
2. Check every predecessor's Done evidence in `backlog/stories.csv`; if not satisfied, STOP and report Blocked.
3. Check `governance/stage_gates.csv` for approved entry gate. Pending gate means STOP.
4. Check access rights/legal privacy constraints relevant to this artifact. Do not invent official APIs.

## Exact work instruction
**Target path:** `docs/pilot/PILOT_GO_NO_GO.md` (planned only)
**Success:** Bundle cites passed gates, tests, privacy review and operations staffing.
**Failure case:** Reject Go if G10 approval or critical signoff missing.

1. Inspect canonical product/legal/architecture decisions and locate `docs/pilot/PILOT_GO_NO_GO.md` (create it only if absent).
2. Draft the narrow deliverable with named reviewer, assumptions, traceability and explicit approval state.
3. Confirm it captures this observable result: Bundle cites passed gates, tests, privacy review and operations staffing.
4. Add a rejection checklist: Reject Go if G10 approval or critical signoff missing.
5. Obtain review evidence or mark Pending; never claim human/legal approval without actual signoff.

## What to return
- Summary of change, list of files actually modified, branch/commit SHA.
- Test IDs T-MHP-0185-POS, T-MHP-0185-NEG, T-MHP-0185-AUTH with command and observed results.
- AC checklist (pass/fail with evidence), unresolved gaps, rollback note.
- If blocked, do not bypass dependencies or gate; record the blocker in CSV and stop.

**Story spec:** [`stories/MHP-0185.md`](../../stories/MHP-0185.md).

## V2 stop/go prerequisite
- Do not compile go/no-go bundle until MHP-0210, MHP-0222, MHP-0232, MHP-0240 have evidence and G11, G12 are approved.

## V3 launch-readiness contract addendum
- **Target:** `docs/pilot/PILOT_GO_NO_GO.md` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Draft go/no-go evidence bundle (inspect repo and approved contract).`.
- **Output:** `Bundle cites passed gates, tests, privacy review and operations staffing`.
- **Risk:** Pilot seller consent, legal reviewer staff and training must be verified externally; V3 executable cross-layer and retry regression not yet run
- **Strong acceptance:** AC1 Given a correctly authorized actor and valid prerequisites, when draft go/no-go evidence bundle is executed, then bundle cites passed gates, tests, privacy review and operations staffing | AC2 Given invalid or contradictory input, when the operation is attempted, then reject Go if G10 approval or critical signoff missing | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in docs/pilot/PILOT_GO_NO_GO.md is covered by a focused passing positive, negative and access-control/review test with attached evidence; V2: Market stats and web/native UAT source/right gaps documented and accepted by human. AC6-V3: Integration contract must be exercised against typed consumer or fake external source; assert unavailable and access-denied states on web/native as applicable. AC7-V3: no unapproved government feed or unsupported verified/title/litigation claim; record actual proof before Done.
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
