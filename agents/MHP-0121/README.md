# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0121

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Case: NotAssessed -> ResearchQueued -> RecordsInReview -> FieldVisitOptional -> ReviewerQA -> PublishedFindings -> Reopened. Field visit not required for all cases.

**Latest acceptance:** Given valid staff assignment and lawful source access, when case moves, then audit actor and evidence; field visit is optional. Given missing evidence, then Inconclusive, not Pass. Unauthorized transitions rejected.

**Latest hard dependencies:** MHP-0090;MHP-0095;MHP-0105;MHP-0110;MHP-0115;MHP-0120;MHP-0429;MHP-0430

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Coding agent execution package — MHP-0121

**Load only this file, `CONTEXT.md`, `TESTS.md` and the referenced story.** Avoid loading the entire 306-story backlog into a small context model.

## Assignment
**Title:** Define verification case state machine
**Epic:** EP-24 | **Wave:** 37 | **Sprint:** S07 | **Status:** Not Started
**Owner:** Backend Engineer | **Budget:** 50 minutes total (25 min implementation, 25 min test/review)

**Hard predecessors:** `MHP-0090`, `MHP-0095`, `MHP-0105`, `MHP-0110`, `MHP-0115`, `MHP-0120`
**Entry gate:** G07 (human approval required if applicable)
**External decision:** Qualified reviewers, SOPs and operational staffing are prerequisites

## Stop/go checks — before editing
1. Fetch current branch and HEAD SHA. Confirm target path and repo architecture; remote and local code may differ.
2. Check every predecessor's Done evidence in `backlog/stories.csv`; if not satisfied, STOP and report Blocked.
3. Check `governance/stage_gates.csv` for approved entry gate. Pending gate means STOP.
4. Check access rights/legal privacy constraints relevant to this artifact. Do not invent official APIs.

## Exact work instruction
**Target path:** `services/api/Modules/Verification/VerificationCaseState.cs` (planned only)
**Success:** Case transitions Intake, EvidencePending, UnderReview, QA, Closed and Reopened.
**Failure case:** Reject skipping QA on high-risk case.

1. Find the existing module/DI conventions; locate the actual entity and GraphQL mutation/query contracts.
2. Declare a single typed command, value object or policy in `services/api/Modules/Verification/VerificationCaseState.cs` with immutable input where practical.
3. Guard actor authorization and cross-owner isolation before reading or changing records.
4. Validate inputs; implement outcome: Case transitions Intake, EvidencePending, UnderReview, QA, Closed and Reopened. Fail closed: Reject skipping QA on high-risk case.
5. Persist atomically where needed; emit a correlation-aware audit event; add positive, negative and unauthorized tests.

## What to return
- Summary of change, list of files actually modified, branch/commit SHA.
- Test IDs T-MHP-0121-POS, T-MHP-0121-NEG, T-MHP-0121-AUTH with command and observed results.
- AC checklist (pass/fail with evidence), unresolved gaps, rollback note.
- If blocked, do not bypass dependencies or gate; record the blocker in CSV and stop.

**Story spec:** [`stories/MHP-0121.md`](../../stories/MHP-0121.md).


## V2 product regression — 2026-10-30
Evidence-review lifecycle separates unreviewed/matched/discrepant/unavailable; approvals require named reviewer.

- `REG-MHP-0121-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0121-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 launch-readiness contract addendum
- **Target:** `services/api/Modules/Verification/VerificationCaseState.cs` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Define verification case state machine (inspect repo and approved contract).`.
- **Output:** `Case transitions Intake, EvidencePending, UnderReview, QA, Closed and Reopened`.
- **Risk:** Qualified reviewers, SOPs and operational staffing are prerequisites | Updated regression tests not executed
- **Strong acceptance:** AC1 Given a correctly authorized actor and valid prerequisites, when define verification case state machine is executed, then case transitions Intake, EvidencePending, UnderReview, QA, Closed and Reopened | AC2 Given invalid or contradictory input, when the operation is attempted, then reject skipping QA on high-risk case | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in services/api/Modules/Verification/VerificationCaseState.cs is covered by a focused passing positive, negative and access-control/review test with attached evidence; AC5 (marketplace regression): Evidence-review lifecycle separates unreviewed/matched/discrepant/unavailable; approvals require named reviewer.
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
