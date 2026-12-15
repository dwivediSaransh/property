# Coding agent execution package — MHP-0016

**Load only this file, `CONTEXT.md`, `TESTS.md` and the referenced story.** Avoid loading the entire 306-story backlog into a small context model.

## Assignment
**Title:** Create .NET build workflow
**Epic:** EP-03 | **Wave:** 9 | **Sprint:** S02 | **Status:** Not Started
**Owner:** Platform Engineer | **Budget:** 50 minutes total (25 min implementation, 25 min test/review)

**Hard predecessors:** `MHP-0015`
**Entry gate:** G02 (human approval required if applicable)
**External decision:** Azure tenant, budget and secrets setup require human provisioning

## Stop/go checks — before editing
1. Fetch current branch and HEAD SHA. Confirm target path and repo architecture; remote and local code may differ.
2. Check every predecessor's Done evidence in `backlog/stories.csv`; if not satisfied, STOP and report Blocked.
3. Check `governance/stage_gates.csv` for approved entry gate. Pending gate means STOP.
4. Check access rights/legal privacy constraints relevant to this artifact. Do not invent official APIs.

## Exact work instruction
**Target path:** `.github/workflows/api-ci.yml` (planned only)
**Success:** PR workflow restores, builds and tests services/api.
**Failure case:** Reject merge when tests fail.

1. Examine existing pipeline/provider configuration; do not provision production resources.
2. Make a minimal non-secret configuration in `.github/workflows/api-ci.yml` with pinned tool/runtime versions.
3. Validate successful expected behavior: PR workflow restores, builds and tests services/api.
4. Add a fail-safe check: Reject merge when tests fail.
5. Document dry-run steps, required permissions, owner and rollback; run local/schema validation where available.

## What to return
- Summary of change, list of files actually modified, branch/commit SHA.
- Test IDs T-MHP-0016-POS, T-MHP-0016-NEG, T-MHP-0016-AUTH with command and observed results.
- AC checklist (pass/fail with evidence), unresolved gaps, rollback note.
- If blocked, do not bypass dependencies or gate; record the blocker in CSV and stop.

**Story spec:** [`stories/MHP-0016.md`](../../stories/MHP-0016.md).

## V3 launch-readiness contract addendum
- **Target:** `.github/workflows/api-ci.yml` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Create .NET build workflow (inspect repo and approved contract).`.
- **Output:** `PR workflow restores, builds and tests services/api`.
- **Risk:** Azure tenant, budget and secrets setup require human provisioning
- **Strong acceptance:** AC1 Given a correctly authorized actor and valid prerequisites, when create .net build workflow is executed, then pR workflow restores, builds and tests services/api | AC2 Given invalid or contradictory input, when the operation is attempted, then reject merge when tests fail | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in .github/workflows/api-ci.yml is covered by a focused passing positive, negative and access-control/review test with attached evidence
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
