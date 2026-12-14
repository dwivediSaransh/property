# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0182

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Define lawful official lookups, case assignment, optional permissioned field visit, reviewer QA, publication, recheck and disputes; prohibit requesting seller legal document uploads.

**Latest acceptance:** Given onboarding case with no papers, SOP sends work to staff research. Given forbidden portal activity, SOP stops and escalates. Given field visit, staff confirms lawful access and physical-scope-only claim.

**Latest hard dependencies:** MHP-0181;MHP-0437

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Coding agent execution package — MHP-0182

**Load only this file, `CONTEXT.md`, `TESTS.md` and the referenced story.** Avoid loading the entire 306-story backlog into a small context model.

## Assignment
**Title:** Write seller and reviewer SOP
**Epic:** EP-36 | **Wave:** 50 | **Sprint:** S09 | **Status:** Not Started
**Owner:** Product or Tech Lead | **Budget:** 50 minutes total (25 min implementation, 25 min test/review)

**Hard predecessors:** `MHP-0181`
**Entry gate:** G09 (human approval required if applicable)
**External decision:** Pilot seller consent, legal reviewer staff and training must be verified externally

## Stop/go checks — before editing
1. Fetch current branch and HEAD SHA. Confirm target path and repo architecture; remote and local code may differ.
2. Check every predecessor's Done evidence in `backlog/stories.csv`; if not satisfied, STOP and report Blocked.
3. Check `governance/stage_gates.csv` for approved entry gate. Pending gate means STOP.
4. Check access rights/legal privacy constraints relevant to this artifact. Do not invent official APIs.

## Exact work instruction
**Target path:** `docs/pilot/REVIEWER_SOP.md` (planned only)
**Success:** SOP states intake, evidence request, QA, escalation and dispute handling.
**Failure case:** Reject onboarding reviewer without training record.

1. Inspect canonical product/legal/architecture decisions and locate `docs/pilot/REVIEWER_SOP.md` (create it only if absent).
2. Draft the narrow deliverable with named reviewer, assumptions, traceability and explicit approval state.
3. Confirm it captures this observable result: SOP states intake, evidence request, QA, escalation and dispute handling.
4. Add a rejection checklist: Reject onboarding reviewer without training record.
5. Obtain review evidence or mark Pending; never claim human/legal approval without actual signoff.

## What to return
- Summary of change, list of files actually modified, branch/commit SHA.
- Test IDs T-MHP-0182-POS, T-MHP-0182-NEG, T-MHP-0182-AUTH with command and observed results.
- AC checklist (pass/fail with evidence), unresolved gaps, rollback note.
- If blocked, do not bypass dependencies or gate; record the blocker in CSV and stop.

**Story spec:** [`stories/MHP-0182.md`](../../stories/MHP-0182.md).

## V3 launch-readiness contract addendum
- **Target:** `docs/pilot/REVIEWER_SOP.md` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Write seller and reviewer SOP (inspect repo and approved contract).`.
- **Output:** `SOP states intake, evidence request, QA, escalation and dispute handling`.
- **Risk:** Pilot seller consent, legal reviewer staff and training must be verified externally
- **Strong acceptance:** AC1 Given a correctly authorized actor and valid prerequisites, when write seller and reviewer sop is executed, then sOP states intake, evidence request, QA, escalation and dispute handling | AC2 Given invalid or contradictory input, when the operation is attempted, then reject onboarding reviewer without training record | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in docs/pilot/REVIEWER_SOP.md is covered by a focused passing positive, negative and access-control/review test with attached evidence
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
