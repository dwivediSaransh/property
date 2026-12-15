# Coding agent execution package — MHP-0010

**Load only this file, `CONTEXT.md`, `TESTS.md` and the referenced story.** Avoid loading the entire 306-story backlog into a small context model.

## Assignment
**Title:** Record unresolved access decisions
**Epic:** EP-01 | **Wave:** 8 | **Sprint:** S02 | **Status:** Not Started
**Owner:** Legal/Compliance Owner | **Budget:** 50 minutes total (25 min implementation, 25 min test/review)

**Hard predecessors:** `MHP-0009`
**Entry gate:** G00 (human approval required if applicable)
**External decision:** Counsel signoff and government data rights remain external prerequisites

## Stop/go checks — before editing
1. Fetch current branch and HEAD SHA. Confirm target path and repo architecture; remote and local code may differ.
2. Check every predecessor's Done evidence in `backlog/stories.csv`; if not satisfied, STOP and report Blocked.
3. Check `governance/stage_gates.csv` for approved entry gate. Pending gate means STOP.
4. Check access rights/legal privacy constraints relevant to this artifact. Do not invent official APIs.

## Exact work instruction
**Target path:** `docs/legal/DATA_ACCESS_DECISIONS.csv` (planned only)
**Success:** Unknown government API and scraping permissions stay Not Approved with owner.
**Failure case:** Reject undocumented automated scraping assumptions.

1. Inspect canonical product/legal/architecture decisions and locate `docs/legal/DATA_ACCESS_DECISIONS.csv` (create it only if absent).
2. Draft the narrow deliverable with named reviewer, assumptions, traceability and explicit approval state.
3. Confirm it captures this observable result: Unknown government API and scraping permissions stay Not Approved with owner.
4. Add a rejection checklist: Reject undocumented automated scraping assumptions.
5. Obtain review evidence or mark Pending; never claim human/legal approval without actual signoff.

## What to return
- Summary of change, list of files actually modified, branch/commit SHA.
- Test IDs T-MHP-0010-POS, T-MHP-0010-NEG, T-MHP-0010-AUTH with command and observed results.
- AC checklist (pass/fail with evidence), unresolved gaps, rollback note.
- If blocked, do not bypass dependencies or gate; record the blocker in CSV and stop.

**Story spec:** [`stories/MHP-0010.md`](../../stories/MHP-0010.md).


## V2 product regression — 2026-10-30
Fail closed when government bulk feeds or paid transaction data rights are unconfirmed; never silently reclassify manual records as official API matches.

- `REG-MHP-0010-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0010-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 launch-readiness contract addendum
- **Target:** `docs/legal/DATA_ACCESS_DECISIONS.csv` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Record unresolved access decisions (inspect repo and approved contract).`.
- **Output:** `Unknown government API and scraping permissions stay Not Approved with owner`.
- **Risk:** Counsel signoff and government data rights remain external prerequisites | Updated regression tests not executed
- **Strong acceptance:** AC1 Given a correctly authorized actor and valid prerequisites, when record unresolved access decisions is executed, then unknown government API and scraping permissions stay Not Approved with owner | AC2 Given invalid or contradictory input, when the operation is attempted, then reject undocumented automated scraping assumptions | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in docs/legal/DATA_ACCESS_DECISIONS.csv is covered by a focused passing positive, negative and access-control/review test with attached evidence; AC5 (marketplace regression): Fail closed when government bulk feeds or paid transaction data rights are unconfirmed; never silently reclassify manual records as official API matches.
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
