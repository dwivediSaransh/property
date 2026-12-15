# Coding agent execution package — MHP-0032

**Load only this file, `CONTEXT.md`, `TESTS.md` and the referenced story.** Avoid loading the entire 306-story backlog into a small context model.

## Assignment
**Title:** Add seller profile schema
**Epic:** EP-06 | **Wave:** 22 | **Sprint:** S04 | **Status:** Not Started
**Owner:** Backend Engineer | **Budget:** 50 minutes total (25 min implementation, 25 min test/review)

**Hard predecessors:** `MHP-0031`
**Entry gate:** G03 (human approval required if applicable)
**External decision:** None specifically identified; verify runtime permissions

## Stop/go checks — before editing
1. Fetch current branch and HEAD SHA. Confirm target path and repo architecture; remote and local code may differ.
2. Check every predecessor's Done evidence in `backlog/stories.csv`; if not satisfied, STOP and report Blocked.
3. Check `governance/stage_gates.csv` for approved entry gate. Pending gate means STOP.
4. Check access rights/legal privacy constraints relevant to this artifact. Do not invent official APIs.

## Exact work instruction
**Target path:** `services/api/Modules/Seller/SellerProfile.cs` (planned only)
**Success:** Profile stores role and declared authority state linked to account.
**Failure case:** Reject profile linked to another owner.

1. Find the existing module/DI conventions; locate the actual entity and GraphQL mutation/query contracts.
2. Declare a single typed command, value object or policy in `services/api/Modules/Seller/SellerProfile.cs` with immutable input where practical.
3. Guard actor authorization and cross-owner isolation before reading or changing records.
4. Validate inputs; implement outcome: Profile stores role and declared authority state linked to account. Fail closed: Reject profile linked to another owner.
5. Persist atomically where needed; emit a correlation-aware audit event; add positive, negative and unauthorized tests.

## What to return
- Summary of change, list of files actually modified, branch/commit SHA.
- Test IDs T-MHP-0032-POS, T-MHP-0032-NEG, T-MHP-0032-AUTH with command and observed results.
- AC checklist (pass/fail with evidence), unresolved gaps, rollback note.
- If blocked, do not bypass dependencies or gate; record the blocker in CSV and stop.

**Story spec:** [`stories/MHP-0032.md`](../../stories/MHP-0032.md).

## V3 launch-readiness contract addendum
- **Target:** `services/api/Modules/Seller/SellerProfile.cs` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Add seller profile schema (inspect repo and approved contract).`.
- **Output:** `Profile stores role and declared authority state linked to account`.
- **Risk:** No implementation evidence; validate against real repository before editing
- **Strong acceptance:** AC1 Given a correctly authorized actor and valid prerequisites, when add seller profile schema is executed, then profile stores role and declared authority state linked to account | AC2 Given invalid or contradictory input, when the operation is attempted, then reject profile linked to another owner | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in services/api/Modules/Seller/SellerProfile.cs is covered by a focused passing positive, negative and access-control/review test with attached evidence
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
