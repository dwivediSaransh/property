# Coding agent execution package — MHP-0181

**Load only this file, `CONTEXT.md`, `TESTS.md` and the referenced story.** Avoid loading the entire 306-story backlog into a small context model.

## Assignment
**Title:** Document pilot coverage matrix
**Epic:** EP-36 | **Wave:** 49 | **Sprint:** S09 | **Status:** Not Started
**Owner:** Product or Tech Lead | **Budget:** 50 minutes total (25 min implementation, 25 min test/review)

**Hard predecessors:** `MHP-0130`, `MHP-0135`, `MHP-0140`, `MHP-0160`, `MHP-0165`, `MHP-0170`, `MHP-0180`
**Entry gate:** G09 (human approval required if applicable)
**External decision:** Pilot seller consent, legal reviewer staff and training must be verified externally

## Stop/go checks — before editing
1. Fetch current branch and HEAD SHA. Confirm target path and repo architecture; remote and local code may differ.
2. Check every predecessor's Done evidence in `backlog/stories.csv`; if not satisfied, STOP and report Blocked.
3. Check `governance/stage_gates.csv` for approved entry gate. Pending gate means STOP.
4. Check access rights/legal privacy constraints relevant to this artifact. Do not invent official APIs.

## Exact work instruction
**Target path:** `docs/pilot/PILOT_COVERAGE.csv` (planned only)
**Success:** Matrix identifies city, property types, property-law applicability and out-of-scope data.
**Failure case:** Reject scope outside approved Pune/PCMC geography.

1. Inspect canonical product/legal/architecture decisions and locate `docs/pilot/PILOT_COVERAGE.csv` (create it only if absent).
2. Draft the narrow deliverable with named reviewer, assumptions, traceability and explicit approval state.
3. Confirm it captures this observable result: Matrix identifies city, property types, property-law applicability and out-of-scope data.
4. Add a rejection checklist: Reject scope outside approved Pune/PCMC geography.
5. Obtain review evidence or mark Pending; never claim human/legal approval without actual signoff.

## What to return
- Summary of change, list of files actually modified, branch/commit SHA.
- Test IDs T-MHP-0181-POS, T-MHP-0181-NEG, T-MHP-0181-AUTH with command and observed results.
- AC checklist (pass/fail with evidence), unresolved gaps, rollback note.
- If blocked, do not bypass dependencies or gate; record the blocker in CSV and stop.

**Story spec:** [`stories/MHP-0181.md`](../../stories/MHP-0181.md).


## V2 product regression — 2026-10-30
Pilot includes agricultural/NA land, resale flat, commercial, parcel ambiguities and sparse/no monthly data cases.

- `REG-MHP-0181-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0181-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 launch-readiness contract addendum
- **Target:** `docs/pilot/PILOT_COVERAGE.csv` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Document pilot coverage matrix (inspect repo and approved contract).`.
- **Output:** `Matrix identifies city, property types, property-law applicability and out-of-scope data`.
- **Risk:** Pilot seller consent, legal reviewer staff and training must be verified externally | Updated regression tests not executed
- **Strong acceptance:** AC1 Given a correctly authorized actor and valid prerequisites, when document pilot coverage matrix is executed, then matrix identifies city, property types, property-law applicability and out-of-scope data | AC2 Given invalid or contradictory input, when the operation is attempted, then reject scope outside approved Pune/PCMC geography | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in docs/pilot/PILOT_COVERAGE.csv is covered by a focused passing positive, negative and access-control/review test with attached evidence; AC5 (marketplace regression): Pilot includes agricultural/NA land, resale flat, commercial, parcel ambiguities and sparse/no monthly data cases.
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
