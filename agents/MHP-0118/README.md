# Coding agent execution package — MHP-0118

**Load only this file, `CONTEXT.md`, `TESTS.md` and the referenced story.** Avoid loading the entire 306-story backlog into a small context model.

## Assignment
**Title:** Implement owner name normalization
**Epic:** EP-23 | **Wave:** 34 | **Sprint:** S06 | **Status:** Not Started
**Owner:** Backend Engineer | **Budget:** 50 minutes total (25 min implementation, 25 min test/review)

**Hard predecessors:** `MHP-0116`
**Entry gate:** G07 (human approval required if applicable)
**External decision:** A qualified legal reviewer must assess legal title; platform must not certify it

## Stop/go checks — before editing
1. Fetch current branch and HEAD SHA. Confirm target path and repo architecture; remote and local code may differ.
2. Check every predecessor's Done evidence in `backlog/stories.csv`; if not satisfied, STOP and report Blocked.
3. Check `governance/stage_gates.csv` for approved entry gate. Pending gate means STOP.
4. Check access rights/legal privacy constraints relevant to this artifact. Do not invent official APIs.

## Exact work instruction
**Target path:** `services/api/Modules/Title/OwnerNameCompare.cs` (planned only)
**Success:** Comparison preserves original scripts and produces reviewable similarity flags.
**Failure case:** Reject transliteration similarity as identity proof.

1. Find the existing module/DI conventions; locate the actual entity and GraphQL mutation/query contracts.
2. Declare a single typed command, value object or policy in `services/api/Modules/Title/OwnerNameCompare.cs` with immutable input where practical.
3. Guard actor authorization and cross-owner isolation before reading or changing records.
4. Validate inputs; implement outcome: Comparison preserves original scripts and produces reviewable similarity flags. Fail closed: Reject transliteration similarity as identity proof.
5. Persist atomically where needed; emit a correlation-aware audit event; add positive, negative and unauthorized tests.

## What to return
- Summary of change, list of files actually modified, branch/commit SHA.
- Test IDs T-MHP-0118-POS, T-MHP-0118-NEG, T-MHP-0118-AUTH with command and observed results.
- AC checklist (pass/fail with evidence), unresolved gaps, rollback note.
- If blocked, do not bypass dependencies or gate; record the blocker in CSV and stop.

**Story spec:** [`stories/MHP-0118.md`](../../stories/MHP-0118.md).

## V3 launch-readiness contract addendum
- **Target:** `services/api/Modules/Title/OwnerNameCompare.cs` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Implement owner name normalization (inspect repo and approved contract).`.
- **Output:** `Comparison preserves original scripts and produces reviewable similarity flags`.
- **Risk:** A qualified legal reviewer must assess legal title; platform must not certify it
- **Strong acceptance:** AC1 Given a correctly authorized actor and valid prerequisites, when implement owner name normalization is executed, then comparison preserves original scripts and produces reviewable similarity flags | AC2 Given invalid or contradictory input, when the operation is attempted, then reject transliteration similarity as identity proof | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in services/api/Modules/Title/OwnerNameCompare.cs is covered by a focused passing positive, negative and access-control/review test with attached evidence
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
