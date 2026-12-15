# Coding agent execution package — MHP-0060

**Load only this file, `CONTEXT.md`, `TESTS.md` and the referenced story.** Avoid loading the entire 306-story backlog into a small context model.

## Assignment
**Title:** Build map pin picker component
**Epic:** EP-11 | **Wave:** 16 | **Sprint:** S03 | **Status:** Not Started
**Owner:** Frontend Engineer | **Budget:** 50 minutes total (25 min implementation, 25 min test/review)

**Hard predecessors:** `MHP-0059`
**Entry gate:** G04 (human approval required if applicable)
**External decision:** Google Maps project, enabled APIs, billing and terms review must be supplied

## Stop/go checks — before editing
1. Fetch current branch and HEAD SHA. Confirm target path and repo architecture; remote and local code may differ.
2. Check every predecessor's Done evidence in `backlog/stories.csv`; if not satisfied, STOP and report Blocked.
3. Check `governance/stage_gates.csv` for approved entry gate. Pending gate means STOP.
4. Check access rights/legal privacy constraints relevant to this artifact. Do not invent official APIs.

## Exact work instruction
**Target path:** `apps/web/src/features/geo/PropertyMapPicker.tsx` (planned only)
**Success:** Picker supports manual pin, fallback and location-permission denial.
**Failure case:** Reject empty location silently marked verified.

1. Inspect sibling client features and generated GraphQL types; do not invent endpoints.
2. Build the smallest typed UI or localization change in `apps/web/src/features/geo/PropertyMapPicker.tsx`; consume existing shared components.
3. On valid input or interaction: Picker supports manual pin, fallback and location-permission denial.
4. On invalid state or a failed network call: Reject empty location silently marked verified; keep client data unchanged or rollback optimistically.
5. Add a focused component or contract test for happy, invalid and unauthorized states; capture screenshot only if UI changed.

## What to return
- Summary of change, list of files actually modified, branch/commit SHA.
- Test IDs T-MHP-0060-POS, T-MHP-0060-NEG, T-MHP-0060-AUTH with command and observed results.
- AC checklist (pass/fail with evidence), unresolved gaps, rollback note.
- If blocked, do not bypass dependencies or gate; record the blocker in CSV and stop.

**Story spec:** [`stories/MHP-0060.md`](../../stories/MHP-0060.md).


## V2 product regression — 2026-10-30
Map pin is approximate until evidence-linked parcel reconciliation; protect sensitive exact coordinates according to listing privacy.

- `REG-MHP-0060-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0060-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 launch-readiness contract addendum
- **Target:** `apps/web/src/features/geo/PropertyMapPicker.tsx` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Build map pin picker component (inspect repo and approved contract).`.
- **Output:** `Picker supports manual pin, fallback and location-permission denial`.
- **Risk:** Google Maps project, enabled APIs, billing and terms review must be supplied | Updated regression tests not executed
- **Strong acceptance:** AC1 Given a correctly authorized actor and valid prerequisites, when build map pin picker component is executed, then picker supports manual pin, fallback and location-permission denial | AC2 Given invalid or contradictory input, when the operation is attempted, then reject empty location silently marked verified | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in apps/web/src/features/geo/PropertyMapPicker.tsx is covered by a focused passing positive, negative and access-control/review test with attached evidence; AC5 (marketplace regression): Map pin is approximate until evidence-linked parcel reconciliation; protect sensitive exact coordinates according to listing privacy.
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
