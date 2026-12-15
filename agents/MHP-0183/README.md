# Coding agent execution package — MHP-0183

**Load only this file, `CONTEXT.md`, `TESTS.md` and the referenced story.** Avoid loading the entire 306-story backlog into a small context model.

## Assignment
**Title:** Generate synthetic demo listings
**Epic:** EP-36 | **Wave:** 50 | **Sprint:** S09 | **Status:** Not Started
**Owner:** Backend/Data Engineer | **Budget:** 50 minutes total (25 min implementation, 25 min test/review)

**Hard predecessors:** `MHP-0181`
**Entry gate:** G09 (human approval required if applicable)
**External decision:** Pilot seller consent, legal reviewer staff and training must be verified externally

## Stop/go checks — before editing
1. Fetch current branch and HEAD SHA. Confirm target path and repo architecture; remote and local code may differ.
2. Check every predecessor's Done evidence in `backlog/stories.csv`; if not satisfied, STOP and report Blocked.
3. Check `governance/stage_gates.csv` for approved entry gate. Pending gate means STOP.
4. Check access rights/legal privacy constraints relevant to this artifact. Do not invent official APIs.

## Exact work instruction
**Target path:** `database/seeds/pilot-demo-listings.json` (planned only)
**Success:** Demo shows flat, land and commercial categories with clearly synthetic values.
**Failure case:** Reject live property marked synthetic without consent.

1. Inspect EF Core model and current migrations before writing `database/seeds/pilot-demo-listings.json`.
2. Introduce additive schema/seed modifications with deterministic names and source provenance.
3. Enforce the constraint: Demo shows flat, land and commercial categories with clearly synthetic values.
4. Ensure invalid or duplicate data fails: Reject live property marked synthetic without consent.
5. Test apply/reverse migration or seed re-run on a disposable local database; never point tests to production.

## What to return
- Summary of change, list of files actually modified, branch/commit SHA.
- Test IDs T-MHP-0183-POS, T-MHP-0183-NEG, T-MHP-0183-AUTH with command and observed results.
- AC checklist (pass/fail with evidence), unresolved gaps, rollback note.
- If blocked, do not bypass dependencies or gate; record the blocker in CSV and stop.

**Story spec:** [`stories/MHP-0183.md`](../../stories/MHP-0183.md).

## V3 launch-readiness contract addendum
- **Target:** `database/seeds/pilot-demo-listings.json` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Generate synthetic demo listings (inspect repo and approved contract).`.
- **Output:** `Demo shows flat, land and commercial categories with clearly synthetic values`.
- **Risk:** Pilot seller consent, legal reviewer staff and training must be verified externally
- **Strong acceptance:** AC1 Given a correctly authorized actor and valid prerequisites, when generate synthetic demo listings is executed, then demo shows flat, land and commercial categories with clearly synthetic values | AC2 Given invalid or contradictory input, when the operation is attempted, then reject live property marked synthetic without consent | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in database/seeds/pilot-demo-listings.json is covered by a focused passing positive, negative and access-control/review test with attached evidence
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
