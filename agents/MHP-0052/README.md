# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0052

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Use short-lived upload grants for seller marketing photos; no deeds, identity or title papers are expected from seller in onboarding. Staff evidence uses a separate internal vault endpoint.

**Latest acceptance:** Given seller has no photos, listing draft still saves. Given optional photo, upload is size/type/owner scoped. Given legal document masquerades as public photo, quarantine and reject public access.

**Latest hard dependencies:** MHP-0051;MHP-0427

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Coding agent execution package — MHP-0052

**Load only this file, `CONTEXT.md`, `TESTS.md` and the referenced story.** Avoid loading the entire 306-story backlog into a small context model.

## Assignment
**Title:** Implement presigned upload request
**Epic:** EP-10 | **Wave:** 30 | **Sprint:** S05 | **Status:** Not Started
**Owner:** Backend Engineer | **Budget:** 50 minutes total (25 min implementation, 25 min test/review)

**Hard predecessors:** `MHP-0051`
**Entry gate:** G04 (human approval required if applicable)
**External decision:** None specifically identified; verify runtime permissions

## Stop/go checks — before editing
1. Fetch current branch and HEAD SHA. Confirm target path and repo architecture; remote and local code may differ.
2. Check every predecessor's Done evidence in `backlog/stories.csv`; if not satisfied, STOP and report Blocked.
3. Check `governance/stage_gates.csv` for approved entry gate. Pending gate means STOP.
4. Check access rights/legal privacy constraints relevant to this artifact. Do not invent official APIs.

## Exact work instruction
**Target path:** `services/api/Modules/Media/RequestUploadMutation.cs` (planned only)
**Success:** Authorized seller receives short-lived scoped upload intent.
**Failure case:** Reject disallowed content type or oversize file.

1. Find the existing module/DI conventions; locate the actual entity and GraphQL mutation/query contracts.
2. Declare a single typed command, value object or policy in `services/api/Modules/Media/RequestUploadMutation.cs` with immutable input where practical.
3. Guard actor authorization and cross-owner isolation before reading or changing records.
4. Validate inputs; implement outcome: Authorized seller receives short-lived scoped upload intent. Fail closed: Reject disallowed content type or oversize file.
5. Persist atomically where needed; emit a correlation-aware audit event; add positive, negative and unauthorized tests.

## What to return
- Summary of change, list of files actually modified, branch/commit SHA.
- Test IDs T-MHP-0052-POS, T-MHP-0052-NEG, T-MHP-0052-AUTH with command and observed results.
- AC checklist (pass/fail with evidence), unresolved gaps, rollback note.
- If blocked, do not bypass dependencies or gate; record the blocker in CSV and stop.

**Story spec:** [`stories/MHP-0052.md`](../../stories/MHP-0052.md).

## V3 launch-readiness contract addendum
- **Target:** `services/api/Modules/Media/RequestUploadMutation.cs` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Implement presigned upload request (inspect repo and approved contract).`.
- **Output:** `Authorized seller receives short-lived scoped upload intent`.
- **Risk:** No implementation evidence; validate against real repository before editing
- **Strong acceptance:** AC1 Given a correctly authorized actor and valid prerequisites, when implement presigned upload request is executed, then authorized seller receives short-lived scoped upload intent | AC2 Given invalid or contradictory input, when the operation is attempted, then reject disallowed content type or oversize file | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in services/api/Modules/Media/RequestUploadMutation.cs is covered by a focused passing positive, negative and access-control/review test with attached evidence
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
