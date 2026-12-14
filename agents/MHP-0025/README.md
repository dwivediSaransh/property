# Coding agent execution package — MHP-0025

**Load only this file, `CONTEXT.md`, `TESTS.md` and the referenced story.** Avoid loading the entire 306-story backlog into a small context model.

## Assignment
**Title:** Seed controlled reference data
**Epic:** EP-04 | **Wave:** 8 | **Sprint:** S02 | **Status:** Not Started
**Owner:** Backend/Data Engineer | **Budget:** 50 minutes total (25 min implementation, 25 min test/review)

**Hard predecessors:** `MHP-0024`
**Entry gate:** G00 (human approval required if applicable)
**External decision:** None specifically identified; verify runtime permissions

## Stop/go checks — before editing
1. Fetch current branch and HEAD SHA. Confirm target path and repo architecture; remote and local code may differ.
2. Check every predecessor's Done evidence in `backlog/stories.csv`; if not satisfied, STOP and report Blocked.
3. Check `governance/stage_gates.csv` for approved entry gate. Pending gate means STOP.
4. Check access rights/legal privacy constraints relevant to this artifact. Do not invent official APIs.

## Exact work instruction
**Target path:** `database/seeds/maharashtra-reference.json` (planned only)
**Success:** Versioned pilot reference data includes codes and provenance.
**Failure case:** Reject unverified seed labels as government canonical identifiers.

1. Inspect EF Core model and current migrations before writing `database/seeds/maharashtra-reference.json`.
2. Introduce additive schema/seed modifications with deterministic names and source provenance.
3. Enforce the constraint: Versioned pilot reference data includes codes and provenance.
4. Ensure invalid or duplicate data fails: Reject unverified seed labels as government canonical identifiers.
5. Test apply/reverse migration or seed re-run on a disposable local database; never point tests to production.

## What to return
- Summary of change, list of files actually modified, branch/commit SHA.
- Test IDs T-MHP-0025-POS, T-MHP-0025-NEG, T-MHP-0025-AUTH with command and observed results.
- AC checklist (pass/fail with evidence), unresolved gaps, rollback note.
- If blocked, do not bypass dependencies or gate; record the blocker in CSV and stop.

**Story spec:** [`stories/MHP-0025.md`](../../stories/MHP-0025.md).

## V3 launch-readiness contract addendum
- **Target:** `database/seeds/maharashtra-reference.json` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Seed controlled reference data (inspect repo and approved contract).`.
- **Output:** `Versioned pilot reference data includes codes and provenance`.
- **Risk:** No implementation evidence; validate against real repository before editing
- **Strong acceptance:** AC1 Given a correctly authorized actor and valid prerequisites, when seed controlled reference data is executed, then versioned pilot reference data includes codes and provenance | AC2 Given invalid or contradictory input, when the operation is attempted, then reject unverified seed labels as government canonical identifiers | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in database/seeds/maharashtra-reference.json is covered by a focused passing positive, negative and access-control/review test with attached evidence
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
