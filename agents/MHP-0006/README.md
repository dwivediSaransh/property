# Coding agent execution package — MHP-0006

**Load only this file, `CONTEXT.md`, `TESTS.md` and the referenced story.** Avoid loading the entire 306-story backlog into a small context model.

## Assignment
**Title:** Write legal claims policy
**Epic:** EP-01 | **Wave:** 5 | **Sprint:** S01 | **Status:** Not Started
**Owner:** Legal/Compliance Owner | **Budget:** 50 minutes total (25 min implementation, 25 min test/review)

**Hard predecessors:** `MHP-0005`
**Entry gate:** G00 (human approval required if applicable)
**External decision:** Counsel signoff and government data rights remain external prerequisites

## Stop/go checks — before editing
1. Fetch current branch and HEAD SHA. Confirm target path and repo architecture; remote and local code may differ.
2. Check every predecessor's Done evidence in `backlog/stories.csv`; if not satisfied, STOP and report Blocked.
3. Check `governance/stage_gates.csv` for approved entry gate. Pending gate means STOP.
4. Check access rights/legal privacy constraints relevant to this artifact. Do not invent official APIs.

## Exact work instruction
**Target path:** `docs/legal/VERIFICATION_CLAIMS.md` (planned only)
**Success:** UI wording differentiates document review from legal certification.
**Failure case:** Reject claims of guaranteed clear title.

1. Inspect canonical product/legal/architecture decisions and locate `docs/legal/VERIFICATION_CLAIMS.md` (create it only if absent).
2. Draft the narrow deliverable with named reviewer, assumptions, traceability and explicit approval state.
3. Confirm it captures this observable result: UI wording differentiates document review from legal certification.
4. Add a rejection checklist: Reject claims of guaranteed clear title.
5. Obtain review evidence or mark Pending; never claim human/legal approval without actual signoff.

## What to return
- Summary of change, list of files actually modified, branch/commit SHA.
- Test IDs T-MHP-0006-POS, T-MHP-0006-NEG, T-MHP-0006-AUTH with command and observed results.
- AC checklist (pass/fail with evidence), unresolved gaps, rollback note.
- If blocked, do not bypass dependencies or gate; record the blocker in CSV and stop.

**Story spec:** [`stories/MHP-0006.md`](../../stories/MHP-0006.md).


## V2 product regression — 2026-10-30
Treat property verified as evidence-check status, not certified title; prohibit unqualified clear-title and no-litigation promises; version buyer disclosures.

- `REG-MHP-0006-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0006-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 launch-readiness contract addendum
- **Target:** `docs/legal/VERIFICATION_CLAIMS.md` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Write legal claims policy (inspect repo and approved contract).`.
- **Output:** `UI wording differentiates document review from legal certification`.
- **Risk:** Counsel signoff and government data rights remain external prerequisites | Updated regression tests not executed
- **Strong acceptance:** AC1 Given a correctly authorized actor and valid prerequisites, when write legal claims policy is executed, then uI wording differentiates document review from legal certification | AC2 Given invalid or contradictory input, when the operation is attempted, then reject claims of guaranteed clear title | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in docs/legal/VERIFICATION_CLAIMS.md is covered by a focused passing positive, negative and access-control/review test with attached evidence; AC5 (marketplace regression): Treat property verified as evidence-check status, not certified title; prohibit unqualified clear-title and no-litigation promises; version buyer disclosures.
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
