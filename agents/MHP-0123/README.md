# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0123

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Coverage is based on attempted staff official-source checks, time and jurisdiction, not whether seller submitted attachments.

**Latest acceptance:** Given no user-provided documents, when staff records credible search attempts, then completeness is computed for searched source types only. Given source unavailable, then state Unavailable and reason. No missing-seller-upload blocker.

**Latest hard dependencies:** MHP-0121;MHP-0431

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Coding agent execution package — MHP-0123

**Load only this file, `CONTEXT.md`, `TESTS.md` and the referenced story.** Avoid loading the entire 306-story backlog into a small context model.

## Assignment
**Title:** Add evidence checklist completion service
**Epic:** EP-24 | **Wave:** 38 | **Sprint:** S07 | **Status:** Not Started
**Owner:** Backend Engineer | **Budget:** 50 minutes total (25 min implementation, 25 min test/review)

**Hard predecessors:** `MHP-0121`
**Entry gate:** G07 (human approval required if applicable)
**External decision:** Qualified reviewers, SOPs and operational staffing are prerequisites

## Stop/go checks — before editing
1. Fetch current branch and HEAD SHA. Confirm target path and repo architecture; remote and local code may differ.
2. Check every predecessor's Done evidence in `backlog/stories.csv`; if not satisfied, STOP and report Blocked.
3. Check `governance/stage_gates.csv` for approved entry gate. Pending gate means STOP.
4. Check access rights/legal privacy constraints relevant to this artifact. Do not invent official APIs.

## Exact work instruction
**Target path:** `services/api/Modules/Verification/ChecklistCompletion.cs` (planned only)
**Success:** Completion computes per-property required documents and unresolved gaps.
**Failure case:** Reject Completed if required evidence absent.

1. Find the existing module/DI conventions; locate the actual entity and GraphQL mutation/query contracts.
2. Declare a single typed command, value object or policy in `services/api/Modules/Verification/ChecklistCompletion.cs` with immutable input where practical.
3. Guard actor authorization and cross-owner isolation before reading or changing records.
4. Validate inputs; implement outcome: Completion computes per-property required documents and unresolved gaps. Fail closed: Reject Completed if required evidence absent.
5. Persist atomically where needed; emit a correlation-aware audit event; add positive, negative and unauthorized tests.

## What to return
- Summary of change, list of files actually modified, branch/commit SHA.
- Test IDs T-MHP-0123-POS, T-MHP-0123-NEG, T-MHP-0123-AUTH with command and observed results.
- AC checklist (pass/fail with evidence), unresolved gaps, rollback note.
- If blocked, do not bypass dependencies or gate; record the blocker in CSV and stop.

**Story spec:** [`stories/MHP-0123.md`](../../stories/MHP-0123.md).

## V3 launch-readiness contract addendum
- **Target:** `services/api/Modules/Verification/ChecklistCompletion.cs` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Add evidence checklist completion service (inspect repo and approved contract).`.
- **Output:** `Completion computes per-property required documents and unresolved gaps`.
- **Risk:** Qualified reviewers, SOPs and operational staffing are prerequisites
- **Strong acceptance:** AC1 Given a correctly authorized actor and valid prerequisites, when add evidence checklist completion service is executed, then completion computes per-property required documents and unresolved gaps | AC2 Given invalid or contradictory input, when the operation is attempted, then reject Completed if required evidence absent | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in services/api/Modules/Verification/ChecklistCompletion.cs is covered by a focused passing positive, negative and access-control/review test with attached evidence
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
