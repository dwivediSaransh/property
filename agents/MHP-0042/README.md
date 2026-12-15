# Coding agent execution package — MHP-0042

**Load only this file, `CONTEXT.md`, `TESTS.md` and the referenced story.** Avoid loading the entire 306-story backlog into a small context model.

## Assignment
**Title:** Implement EF Core listing migration
**Epic:** EP-08 | **Wave:** 26 | **Sprint:** S05 | **Status:** Not Started
**Owner:** Backend/Data Engineer | **Budget:** 50 minutes total (25 min implementation, 25 min test/review)

**Hard predecessors:** `MHP-0041`
**Entry gate:** G04 (human approval required if applicable)
**External decision:** None specifically identified; verify runtime permissions

## Stop/go checks — before editing
1. Fetch current branch and HEAD SHA. Confirm target path and repo architecture; remote and local code may differ.
2. Check every predecessor's Done evidence in `backlog/stories.csv`; if not satisfied, STOP and report Blocked.
3. Check `governance/stage_gates.csv` for approved entry gate. Pending gate means STOP.
4. Check access rights/legal privacy constraints relevant to this artifact. Do not invent official APIs.

## Exact work instruction
**Target path:** `services/api/Persistence/Migrations/ListingInitial.cs` (planned only)
**Success:** Migration creates normalized property, listing and seller link tables.
**Failure case:** Reject breaking migration without down strategy.

1. Inspect EF Core model and current migrations before writing `services/api/Persistence/Migrations/ListingInitial.cs`.
2. Introduce additive schema/seed modifications with deterministic names and source provenance.
3. Enforce the constraint: Migration creates normalized property, listing and seller link tables.
4. Ensure invalid or duplicate data fails: Reject breaking migration without down strategy.
5. Test apply/reverse migration or seed re-run on a disposable local database; never point tests to production.

## What to return
- Summary of change, list of files actually modified, branch/commit SHA.
- Test IDs T-MHP-0042-POS, T-MHP-0042-NEG, T-MHP-0042-AUTH with command and observed results.
- AC checklist (pass/fail with evidence), unresolved gaps, rollback note.
- If blocked, do not bypass dependencies or gate; record the blocker in CSV and stop.

**Story spec:** [`stories/MHP-0042.md`](../../stories/MHP-0042.md).

## V3 launch-readiness contract addendum
- **Target:** `services/api/Persistence/Migrations/ListingInitial.cs` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Implement EF Core listing migration (inspect repo and approved contract).`.
- **Output:** `Migration creates normalized property, listing and seller link tables`.
- **Risk:** No implementation evidence; validate against real repository before editing; V3 executable cross-layer and retry regression not yet run
- **Strong acceptance:** AC1 Given a correctly authorized actor and valid prerequisites, when implement ef core listing migration is executed, then migration creates normalized property, listing and seller link tables | AC2 Given invalid or contradictory input, when the operation is attempted, then reject breaking migration without down strategy | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in services/api/Persistence/Migrations/ListingInitial.cs is covered by a focused passing positive, negative and access-control/review test with attached evidence AC6-V3: Integration contract must be exercised against typed consumer or fake external source; assert unavailable and access-denied states on web/native as applicable. AC7-V3: no unapproved government feed or unsupported verified/title/litigation claim; record actual proof before Done.
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
