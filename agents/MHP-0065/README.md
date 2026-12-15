# Coding agent execution package — MHP-0065

**Load only this file, `CONTEXT.md`, `TESTS.md` and the referenced story.** Avoid loading the entire 306-story backlog into a small context model.

## Assignment
**Title:** Build search and filter UI
**Epic:** EP-12 | **Wave:** 32 | **Sprint:** S06 | **Status:** Not Started
**Owner:** Frontend Engineer | **Budget:** 50 minutes total (25 min implementation, 25 min test/review)

**Hard predecessors:** `MHP-0064`
**Entry gate:** G05 (human approval required if applicable)
**External decision:** None specifically identified; verify runtime permissions

## Stop/go checks — before editing
1. Fetch current branch and HEAD SHA. Confirm target path and repo architecture; remote and local code may differ.
2. Check every predecessor's Done evidence in `backlog/stories.csv`; if not satisfied, STOP and report Blocked.
3. Check `governance/stage_gates.csv` for approved entry gate. Pending gate means STOP.
4. Check access rights/legal privacy constraints relevant to this artifact. Do not invent official APIs.

## Exact work instruction
**Target path:** `apps/web/src/features/discovery/SearchResults.tsx` (planned only)
**Success:** Results sync filters and map/list URL state.
**Failure case:** Reject stale response overwriting newer filter selection.

1. Inspect sibling client features and generated GraphQL types; do not invent endpoints.
2. Build the smallest typed UI or localization change in `apps/web/src/features/discovery/SearchResults.tsx`; consume existing shared components.
3. On valid input or interaction: Results sync filters and map/list URL state.
4. On invalid state or a failed network call: Reject stale response overwriting newer filter selection; keep client data unchanged or rollback optimistically.
5. Add a focused component or contract test for happy, invalid and unauthorized states; capture screenshot only if UI changed.

## What to return
- Summary of change, list of files actually modified, branch/commit SHA.
- Test IDs T-MHP-0065-POS, T-MHP-0065-NEG, T-MHP-0065-AUTH with command and observed results.
- AC checklist (pass/fail with evidence), unresolved gaps, rollback note.
- If blocked, do not bypass dependencies or gate; record the blocker in CSV and stop.

**Story spec:** [`stories/MHP-0065.md`](../../stories/MHP-0065.md).


## V2 product regression — 2026-10-30
Web search bar supports 3 locality chips, list/map toggle, clear-all, deep-linkable filters, zero-results, sorting, loading and retry.

- `REG-MHP-0065-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0065-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 launch-readiness contract addendum
- **Target:** `apps/web/src/features/discovery/SearchResults.tsx` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Build search and filter UI (inspect repo and approved contract).`.
- **Output:** `Results sync filters and map/list URL state`.
- **Risk:** No implementation evidence; validate against real repository before editing | Updated regression tests not executed; V3 executable cross-layer and retry regression not yet run
- **Strong acceptance:** AC1 Given a correctly authorized actor and valid prerequisites, when build search and filter ui is executed, then results sync filters and map/list URL state | AC2 Given invalid or contradictory input, when the operation is attempted, then reject stale response overwriting newer filter selection | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in apps/web/src/features/discovery/SearchResults.tsx is covered by a focused passing positive, negative and access-control/review test with attached evidence; AC5 (marketplace regression): Web search bar supports 3 locality chips, list/map toggle, clear-all, deep-linkable filters, zero-results, sorting, loading and retry. AC6-V3: Integration contract must be exercised against typed consumer or fake external source; assert unavailable and access-denied states on web/native as applicable. AC7-V3: no unapproved government feed or unsupported verified/title/litigation claim; record actual proof before Done.
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
