# Coding agent execution package — MHP-0166

**Load only this file, `CONTEXT.md`, `TESTS.md` and the referenced story.** Avoid loading the entire 306-story backlog into a small context model.

## Assignment
**Title:** Bootstrap React Native navigation shell
**Epic:** EP-33 | **Wave:** 45 | **Sprint:** S08 | **Status:** Not Started
**Owner:** Mobile Engineer | **Budget:** 50 minutes total (25 min implementation, 25 min test/review)

**Hard predecessors:** `MHP-0040`, `MHP-0070`, `MHP-0085`, `MHP-0150`
**Entry gate:** G08 (human approval required if applicable)
**External decision:** iOS signing and Android publishing accounts external to source code

## Stop/go checks — before editing
1. Fetch current branch and HEAD SHA. Confirm target path and repo architecture; remote and local code may differ.
2. Check every predecessor's Done evidence in `backlog/stories.csv`; if not satisfied, STOP and report Blocked.
3. Check `governance/stage_gates.csv` for approved entry gate. Pending gate means STOP.
4. Check access rights/legal privacy constraints relevant to this artifact. Do not invent official APIs.

## Exact work instruction
**Target path:** `apps/mobile/src/navigation/AppNavigator.tsx` (planned only)
**Success:** Navigation separates auth, buyer, seller and app settings stacks.
**Failure case:** Reject unauthorized deep link.

1. Inspect sibling client features and generated GraphQL types; do not invent endpoints.
2. Build the smallest typed UI or localization change in `apps/mobile/src/navigation/AppNavigator.tsx`; consume existing shared components.
3. On valid input or interaction: Navigation separates auth, buyer, seller and app settings stacks.
4. On invalid state or a failed network call: Reject unauthorized deep link; keep client data unchanged or rollback optimistically.
5. Add a focused component or contract test for happy, invalid and unauthorized states; capture screenshot only if UI changed.

## What to return
- Summary of change, list of files actually modified, branch/commit SHA.
- Test IDs T-MHP-0166-POS, T-MHP-0166-NEG, T-MHP-0166-AUTH with command and observed results.
- AC checklist (pass/fail with evidence), unresolved gaps, rollback note.
- If blocked, do not bypass dependencies or gate; record the blocker in CSV and stop.

**Story spec:** [`stories/MHP-0166.md`](../../stories/MHP-0166.md).


## V2 product regression — 2026-10-30
Native shell has buyer/seller roles and deep-link handling with Android back navigation and iOS safe areas.

- `REG-MHP-0166-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0166-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 launch-readiness contract addendum
- **Target:** `apps/mobile/src/navigation/AppNavigator.tsx` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Bootstrap React Native navigation shell (inspect repo and approved contract).`.
- **Output:** `Navigation separates auth, buyer, seller and app settings stacks`.
- **Risk:** iOS signing and Android publishing accounts external to source code | Updated regression tests not executed; V3 executable cross-layer and retry regression not yet run
- **Strong acceptance:** AC1 Given a correctly authorized actor and valid prerequisites, when bootstrap react native navigation shell is executed, then navigation separates auth, buyer, seller and app settings stacks | AC2 Given invalid or contradictory input, when the operation is attempted, then reject unauthorized deep link | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in apps/mobile/src/navigation/AppNavigator.tsx is covered by a focused passing positive, negative and access-control/review test with attached evidence; AC5 (marketplace regression): Native shell has buyer/seller roles and deep-link handling with Android back navigation and iOS safe areas. AC6-V3: Integration contract must be exercised against typed consumer or fake external source; assert unavailable and access-denied states on web/native as applicable. AC7-V3: no unapproved government feed or unsupported verified/title/litigation claim; record actual proof before Done.
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
