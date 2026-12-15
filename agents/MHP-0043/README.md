# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0043

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Draft saves location, type, approximate area, price, seller declaration and opt-in contact; verifies no records.

**Latest acceptance:** Given only required fields, when seller saves draft, then Draft persists without property documents. Given lack of research, then researchStatus=NotAssessed and ownership is not claimed verified. Given foreign tenant, mutation denies.

**Latest hard dependencies:** MHP-0041;MHP-0427

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Coding agent execution package — MHP-0043

**Load only this file, `CONTEXT.md`, `TESTS.md` and the referenced story.** Avoid loading the entire 306-story backlog into a small context model.

## Assignment
**Title:** Add create-listing-draft mutation
**Epic:** EP-08 | **Wave:** 26 | **Sprint:** S05 | **Status:** Not Started
**Owner:** Backend Engineer | **Budget:** 50 minutes total (25 min implementation, 25 min test/review)

**Hard predecessors:** `MHP-0041`
**Entry gate:** G04 (human approval required if applicable)
**External decision:** None specifically identified; verify runtime permissions

## Stop/go checks — before editing
1. Fetch current branch and HEAD SHA. Confirm target path and repo architecture; remote and local code may differ.
2. Check every predecessor's Done evidence in `backlog/stories.csv`; if not satisfied, STOP and report Blocked.
3. Check `governance/stage_gates.csv` for approved entry gate. Pending gate means STOP.
4. Check access rights/legal privacy constraints relevant to this artifact. Do not invent official APIs.

## Exact work instruction
**Target path:** `services/api/Modules/Listing/CreateListingDraft.cs` (planned only)
**Success:** Authorized seller creates draft listing scoped to owned profile.
**Failure case:** Reject seller profile mismatch.

1. Find the existing module/DI conventions; locate the actual entity and GraphQL mutation/query contracts.
2. Declare a single typed command, value object or policy in `services/api/Modules/Listing/CreateListingDraft.cs` with immutable input where practical.
3. Guard actor authorization and cross-owner isolation before reading or changing records.
4. Validate inputs; implement outcome: Authorized seller creates draft listing scoped to owned profile. Fail closed: Reject seller profile mismatch.
5. Persist atomically where needed; emit a correlation-aware audit event; add positive, negative and unauthorized tests.

## What to return
- Summary of change, list of files actually modified, branch/commit SHA.
- Test IDs T-MHP-0043-POS, T-MHP-0043-NEG, T-MHP-0043-AUTH with command and observed results.
- AC checklist (pass/fail with evidence), unresolved gaps, rollback note.
- If blocked, do not bypass dependencies or gate; record the blocker in CSV and stop.

**Story spec:** [`stories/MHP-0043.md`](../../stories/MHP-0043.md).

## V3 launch-readiness contract addendum
- **Target:** `services/api/Modules/Listing/CreateListingDraft.cs` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Add create-listing-draft mutation (inspect repo and approved contract).`.
- **Output:** `Authorized seller creates draft listing scoped to owned profile`.
- **Risk:** No implementation evidence; validate against real repository before editing; V3 executable cross-layer and retry regression not yet run
- **Strong acceptance:** AC1 Given a correctly authorized actor and valid prerequisites, when add create-listing-draft mutation is executed, then authorized seller creates draft listing scoped to owned profile | AC2 Given invalid or contradictory input, when the operation is attempted, then reject seller profile mismatch | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in services/api/Modules/Listing/CreateListingDraft.cs is covered by a focused passing positive, negative and access-control/review test with attached evidence AC6-V3: Integration contract must be exercised against typed consumer or fake external source; assert unavailable and access-denied states on web/native as applicable. AC7-V3: no unapproved government feed or unsupported verified/title/litigation claim; record actual proof before Done.
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
