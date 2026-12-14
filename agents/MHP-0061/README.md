# Coding agent execution package — MHP-0061

**Load only this file, `CONTEXT.md`, `TESTS.md` and the referenced story.** Avoid loading the entire 306-story backlog into a small context model.

## Assignment
**Title:** Define listing filter DTO
**Epic:** EP-12 | **Wave:** 29 | **Sprint:** S05 | **Status:** Not Started
**Owner:** Backend Engineer | **Budget:** 50 minutes total (25 min implementation, 25 min test/review)

**Hard predecessors:** `MHP-0045`, `MHP-0060`, `MHP-0175`
**Entry gate:** G05 (human approval required if applicable)
**External decision:** None specifically identified; verify runtime permissions

## Stop/go checks — before editing
1. Fetch current branch and HEAD SHA. Confirm target path and repo architecture; remote and local code may differ.
2. Check every predecessor's Done evidence in `backlog/stories.csv`; if not satisfied, STOP and report Blocked.
3. Check `governance/stage_gates.csv` for approved entry gate. Pending gate means STOP.
4. Check access rights/legal privacy constraints relevant to this artifact. Do not invent official APIs.

## Exact work instruction
**Target path:** `services/api/Modules/Discovery/ListingFilters.cs` (planned only)
**Success:** Filter supports city, locality, price, type, area, status and verified-evidence indicator.
**Failure case:** Reject invalid min/max filters.

1. Find the existing module/DI conventions; locate the actual entity and GraphQL mutation/query contracts.
2. Declare a single typed command, value object or policy in `services/api/Modules/Discovery/ListingFilters.cs` with immutable input where practical.
3. Guard actor authorization and cross-owner isolation before reading or changing records.
4. Validate inputs; implement outcome: Filter supports city, locality, price, type, area, status and verified-evidence indicator. Fail closed: Reject invalid min/max filters.
5. Persist atomically where needed; emit a correlation-aware audit event; add positive, negative and unauthorized tests.

## What to return
- Summary of change, list of files actually modified, branch/commit SHA.
- Test IDs T-MHP-0061-POS, T-MHP-0061-NEG, T-MHP-0061-AUTH with command and observed results.
- AC checklist (pass/fail with evidence), unresolved gaps, rollback note.
- If blocked, do not bypass dependencies or gate; record the blocker in CSV and stop.

**Story spec:** [`stories/MHP-0061.md`](../../stories/MHP-0061.md).


## V2 product regression — 2026-10-30
Filter DTO includes category-specific area, price, district/taluka/village/locality, survey/CTS, amenities, seller capacity, trust level and data freshness.

- `REG-MHP-0061-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0061-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 launch-readiness contract addendum
- **Target:** `services/api/Modules/Discovery/ListingFilters.cs` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Define listing filter DTO (inspect repo and approved contract).`.
- **Output:** `Filter supports city, locality, price, type, area, status and verified-evidence indicator`.
- **Risk:** No implementation evidence; validate against real repository before editing | Updated regression tests not executed
- **Strong acceptance:** AC1 Given a correctly authorized actor and valid prerequisites, when define listing filter dto is executed, then filter supports city, locality, price, type, area, status and verified-evidence indicator | AC2 Given invalid or contradictory input, when the operation is attempted, then reject invalid min/max filters | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in services/api/Modules/Discovery/ListingFilters.cs is covered by a focused passing positive, negative and access-control/review test with attached evidence; AC5 (marketplace regression): Filter DTO includes category-specific area, price, district/taluka/village/locality, survey/CTS, amenities, seller capacity, trust level and data freshness.
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
