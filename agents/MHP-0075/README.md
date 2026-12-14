# Coding agent execution package — MHP-0075

**Load only this file, `CONTEXT.md`, `TESTS.md` and the referenced story.** Avoid loading the entire 306-story backlog into a small context model.

## Assignment
**Title:** Build lead dashboard panel
**Epic:** EP-14 | **Wave:** 40 | **Sprint:** S07 | **Status:** Not Started
**Owner:** Frontend Engineer | **Budget:** 50 minutes total (25 min implementation, 25 min test/review)

**Hard predecessors:** `MHP-0074`
**Entry gate:** G05 (human approval required if applicable)
**External decision:** None specifically identified; verify runtime permissions

## Stop/go checks — before editing
1. Fetch current branch and HEAD SHA. Confirm target path and repo architecture; remote and local code may differ.
2. Check every predecessor's Done evidence in `backlog/stories.csv`; if not satisfied, STOP and report Blocked.
3. Check `governance/stage_gates.csv` for approved entry gate. Pending gate means STOP.
4. Check access rights/legal privacy constraints relevant to this artifact. Do not invent official APIs.

## Exact work instruction
**Target path:** `apps/web/src/features/matching/LeadDashboard.tsx` (planned only)
**Success:** Dashboard groups new, accepted and declined lead states.
**Failure case:** Reject stale lead controls after declined state.

1. Inspect sibling client features and generated GraphQL types; do not invent endpoints.
2. Build the smallest typed UI or localization change in `apps/web/src/features/matching/LeadDashboard.tsx`; consume existing shared components.
3. On valid input or interaction: Dashboard groups new, accepted and declined lead states.
4. On invalid state or a failed network call: Reject stale lead controls after declined state; keep client data unchanged or rollback optimistically.
5. Add a focused component or contract test for happy, invalid and unauthorized states; capture screenshot only if UI changed.

## What to return
- Summary of change, list of files actually modified, branch/commit SHA.
- Test IDs T-MHP-0075-POS, T-MHP-0075-NEG, T-MHP-0075-AUTH with command and observed results.
- AC checklist (pass/fail with evidence), unresolved gaps, rollback note.
- If blocked, do not bypass dependencies or gate; record the blocker in CSV and stop.

**Story spec:** [`stories/MHP-0075.md`](../../stories/MHP-0075.md).


## V2 product regression — 2026-10-30
Lead panel separates interested, contacted and qualified; masked contact until allowed, anti-spam controls and audit.

- `REG-MHP-0075-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0075-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 launch-readiness contract addendum
- **Target:** `apps/web/src/features/matching/LeadDashboard.tsx` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Build lead dashboard panel (inspect repo and approved contract).`.
- **Output:** `Dashboard groups new, accepted and declined lead states`.
- **Risk:** No implementation evidence; validate against real repository before editing | Updated regression tests not executed
- **Strong acceptance:** AC1 Given a correctly authorized actor and valid prerequisites, when build lead dashboard panel is executed, then dashboard groups new, accepted and declined lead states | AC2 Given invalid or contradictory input, when the operation is attempted, then reject stale lead controls after declined state | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in apps/web/src/features/matching/LeadDashboard.tsx is covered by a focused passing positive, negative and access-control/review test with attached evidence; AC5 (marketplace regression): Lead panel separates interested, contacted and qualified; masked contact until allowed, anti-spam controls and audit.
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
