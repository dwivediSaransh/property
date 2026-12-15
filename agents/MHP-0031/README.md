# Coding agent execution package — MHP-0031

**Load only this file, `CONTEXT.md`, `TESTS.md` and the referenced story.** Avoid loading the entire 306-story backlog into a small context model.

## Assignment
**Title:** Create seller capacity catalog
**Epic:** EP-06 | **Wave:** 21 | **Sprint:** S04 | **Status:** Not Started
**Owner:** Backend Engineer | **Budget:** 50 minutes total (25 min implementation, 25 min test/review)

**Hard predecessors:** `MHP-0010`, `MHP-0025`, `MHP-0030`, `MHP-0175`
**Entry gate:** G03 (human approval required if applicable)
**External decision:** None specifically identified; verify runtime permissions

## Stop/go checks — before editing
1. Fetch current branch and HEAD SHA. Confirm target path and repo architecture; remote and local code may differ.
2. Check every predecessor's Done evidence in `backlog/stories.csv`; if not satisfied, STOP and report Blocked.
3. Check `governance/stage_gates.csv` for approved entry gate. Pending gate means STOP.
4. Check access rights/legal privacy constraints relevant to this artifact. Do not invent official APIs.

## Exact work instruction
**Target path:** `services/api/Modules/Seller/SellerCapacity.cs` (planned only)
**Success:** Capacity enumerates owner, co-owner, authorized agent, broker and promoter.
**Failure case:** Reject unsupported capacity.

1. Find the existing module/DI conventions; locate the actual entity and GraphQL mutation/query contracts.
2. Declare a single typed command, value object or policy in `services/api/Modules/Seller/SellerCapacity.cs` with immutable input where practical.
3. Guard actor authorization and cross-owner isolation before reading or changing records.
4. Validate inputs; implement outcome: Capacity enumerates owner, co-owner, authorized agent, broker and promoter. Fail closed: Reject unsupported capacity.
5. Persist atomically where needed; emit a correlation-aware audit event; add positive, negative and unauthorized tests.

## What to return
- Summary of change, list of files actually modified, branch/commit SHA.
- Test IDs T-MHP-0031-POS, T-MHP-0031-NEG, T-MHP-0031-AUTH with command and observed results.
- AC checklist (pass/fail with evidence), unresolved gaps, rollback note.
- If blocked, do not bypass dependencies or gate; record the blocker in CSV and stop.

**Story spec:** [`stories/MHP-0031.md`](../../stories/MHP-0031.md).


## V2 product regression — 2026-10-30
Distinguish legal owner, co-owner, POA, registered agent and builder; authority evidence requirements change by capacity.

- `REG-MHP-0031-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0031-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 launch-readiness contract addendum
- **Target:** `services/api/Modules/Seller/SellerCapacity.cs` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Create seller capacity catalog (inspect repo and approved contract).`.
- **Output:** `Capacity enumerates owner, co-owner, authorized agent, broker and promoter`.
- **Risk:** No implementation evidence; validate against real repository before editing | Updated regression tests not executed
- **Strong acceptance:** AC1 Given a correctly authorized actor and valid prerequisites, when create seller capacity catalog is executed, then capacity enumerates owner, co-owner, authorized agent, broker and promoter | AC2 Given invalid or contradictory input, when the operation is attempted, then reject unsupported capacity | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in services/api/Modules/Seller/SellerCapacity.cs is covered by a focused passing positive, negative and access-control/review test with attached evidence; AC5 (marketplace regression): Distinguish legal owner, co-owner, POA, registered agent and builder; authority evidence requirements change by capacity.
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
