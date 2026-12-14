# Coding agent execution package — MHP-0149

**Load only this file, `CONTEXT.md`, `TESTS.md` and the referenced story.** Avoid loading the entire 306-story backlog into a small context model.

## Assignment
**Title:** Create design token reference
**Epic:** EP-29 | **Wave:** 27 | **Sprint:** S05 | **Status:** Not Started
**Owner:** Frontend Engineer | **Budget:** 50 minutes total (25 min implementation, 25 min test/review)

**Hard predecessors:** `MHP-0147`, `MHP-0148`
**Entry gate:** G05 (human approval required if applicable)
**External decision:** Professional translation/legal phrase approval needed before public release

## Stop/go checks — before editing
1. Fetch current branch and HEAD SHA. Confirm target path and repo architecture; remote and local code may differ.
2. Check every predecessor's Done evidence in `backlog/stories.csv`; if not satisfied, STOP and report Blocked.
3. Check `governance/stage_gates.csv` for approved entry gate. Pending gate means STOP.
4. Check access rights/legal privacy constraints relevant to this artifact. Do not invent official APIs.

## Exact work instruction
**Target path:** `apps/web/src/styles/tokens.css` (planned only)
**Success:** Tokens define focus, spacing, typography and state contrasts.
**Failure case:** Reject low-contrast status-only communication.

1. Inspect sibling client features and generated GraphQL types; do not invent endpoints.
2. Build the smallest typed UI or localization change in `apps/web/src/styles/tokens.css`; consume existing shared components.
3. On valid input or interaction: Tokens define focus, spacing, typography and state contrasts.
4. On invalid state or a failed network call: Reject low-contrast status-only communication; keep client data unchanged or rollback optimistically.
5. Add a focused component or contract test for happy, invalid and unauthorized states; capture screenshot only if UI changed.

## What to return
- Summary of change, list of files actually modified, branch/commit SHA.
- Test IDs T-MHP-0149-POS, T-MHP-0149-NEG, T-MHP-0149-AUTH with command and observed results.
- AC checklist (pass/fail with evidence), unresolved gaps, rollback note.
- If blocked, do not bypass dependencies or gate; record the blocker in CSV and stop.

**Story spec:** [`stories/MHP-0149.md`](../../stories/MHP-0149.md).

## V3 launch-readiness contract addendum
- **Target:** `apps/web/src/styles/tokens.css` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Create design token reference (inspect repo and approved contract).`.
- **Output:** `Tokens define focus, spacing, typography and state contrasts`.
- **Risk:** Professional translation/legal phrase approval needed before public release
- **Strong acceptance:** AC1 Given a correctly authorized actor and valid prerequisites, when create design token reference is executed, then tokens define focus, spacing, typography and state contrasts | AC2 Given invalid or contradictory input, when the operation is attempted, then reject low-contrast status-only communication | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in apps/web/src/styles/tokens.css is covered by a focused passing positive, negative and access-control/review test with attached evidence
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
