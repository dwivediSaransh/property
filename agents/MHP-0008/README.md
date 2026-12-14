# Coding agent execution package — MHP-0008

**Load only this file, `CONTEXT.md`, `TESTS.md` and the referenced story.** Avoid loading the entire 306-story backlog into a small context model.

## Assignment
**Title:** Define consent and lawful basis checklist
**Epic:** EP-01 | **Wave:** 6 | **Sprint:** S01 | **Status:** Not Started
**Owner:** Legal/Compliance Owner | **Budget:** 50 minutes total (25 min implementation, 25 min test/review)

**Hard predecessors:** `MHP-0006`
**Entry gate:** G00 (human approval required if applicable)
**External decision:** Counsel signoff and government data rights remain external prerequisites

## Stop/go checks — before editing
1. Fetch current branch and HEAD SHA. Confirm target path and repo architecture; remote and local code may differ.
2. Check every predecessor's Done evidence in `backlog/stories.csv`; if not satisfied, STOP and report Blocked.
3. Check `governance/stage_gates.csv` for approved entry gate. Pending gate means STOP.
4. Check access rights/legal privacy constraints relevant to this artifact. Do not invent official APIs.

## Exact work instruction
**Target path:** `docs/legal/CONSENT_MATRIX.md` (planned only)
**Success:** Consent matrix maps actor, purpose, retention and revocation to evidence.
**Failure case:** Reject processing without recorded lawful basis.

1. Inspect canonical product/legal/architecture decisions and locate `docs/legal/CONSENT_MATRIX.md` (create it only if absent).
2. Draft the narrow deliverable with named reviewer, assumptions, traceability and explicit approval state.
3. Confirm it captures this observable result: Consent matrix maps actor, purpose, retention and revocation to evidence.
4. Add a rejection checklist: Reject processing without recorded lawful basis.
5. Obtain review evidence or mark Pending; never claim human/legal approval without actual signoff.

## What to return
- Summary of change, list of files actually modified, branch/commit SHA.
- Test IDs T-MHP-0008-POS, T-MHP-0008-NEG, T-MHP-0008-AUTH with command and observed results.
- AC checklist (pass/fail with evidence), unresolved gaps, rollback note.
- If blocked, do not bypass dependencies or gate; record the blocker in CSV and stop.

**Story spec:** [`stories/MHP-0008.md`](../../stories/MHP-0008.md).


## V2 product regression — 2026-10-30
Record seller consent, permitted processing, private-document visibility, buyer access scope, redaction, and revocation propagation.

- `REG-MHP-0008-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0008-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 launch-readiness contract addendum
- **Target:** `docs/legal/CONSENT_MATRIX.md` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Define consent and lawful basis checklist (inspect repo and approved contract).`.
- **Output:** `Consent matrix maps actor, purpose, retention and revocation to evidence`.
- **Risk:** Counsel signoff and government data rights remain external prerequisites | Updated regression tests not executed
- **Strong acceptance:** AC1 Given a correctly authorized actor and valid prerequisites, when define consent and lawful basis checklist is executed, then consent matrix maps actor, purpose, retention and revocation to evidence | AC2 Given invalid or contradictory input, when the operation is attempted, then reject processing without recorded lawful basis | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in docs/legal/CONSENT_MATRIX.md is covered by a focused passing positive, negative and access-control/review test with attached evidence; AC5 (marketplace regression): Record seller consent, permitted processing, private-document visibility, buyer access scope, redaction, and revocation propagation.
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
