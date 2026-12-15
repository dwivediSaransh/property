# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0035

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Show mobile OTP/account, role, contact consent, declaration, save/resume. Do not display legal document upload inputs.

**Latest acceptance:** Given no attachments, when seller completes required declaration, then onboarding proceeds. Given consent unchecked, when contact visibility is requested, then reject. Given staff-only evidence fields, then seller cannot read or mutate them.

**Latest hard dependencies:** MHP-0034;MHP-0427

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Coding agent execution package — MHP-0035

**Load only this file, `CONTEXT.md`, `TESTS.md` and the referenced story.** Avoid loading the entire 306-story backlog into a small context model.

## Assignment
**Title:** Build seller role web form
**Epic:** EP-06 | **Wave:** 24 | **Sprint:** S04 | **Status:** Not Started
**Owner:** Frontend Engineer | **Budget:** 50 minutes total (25 min implementation, 25 min test/review)

**Hard predecessors:** `MHP-0034`
**Entry gate:** G03 (human approval required if applicable)
**External decision:** None specifically identified; verify runtime permissions

## Stop/go checks — before editing
1. Fetch current branch and HEAD SHA. Confirm target path and repo architecture; remote and local code may differ.
2. Check every predecessor's Done evidence in `backlog/stories.csv`; if not satisfied, STOP and report Blocked.
3. Check `governance/stage_gates.csv` for approved entry gate. Pending gate means STOP.
4. Check access rights/legal privacy constraints relevant to this artifact. Do not invent official APIs.

## Exact work instruction
**Target path:** `apps/web/src/features/seller/SellerRoleStep.tsx` (planned only)
**Success:** Form shows conditional fields and draft/resume state.
**Failure case:** Reject submit with missing role-specific field.

1. Inspect sibling client features and generated GraphQL types; do not invent endpoints.
2. Build the smallest typed UI or localization change in `apps/web/src/features/seller/SellerRoleStep.tsx`; consume existing shared components.
3. On valid input or interaction: Form shows conditional fields and draft/resume state.
4. On invalid state or a failed network call: Reject submit with missing role-specific field; keep client data unchanged or rollback optimistically.
5. Add a focused component or contract test for happy, invalid and unauthorized states; capture screenshot only if UI changed.

## What to return
- Summary of change, list of files actually modified, branch/commit SHA.
- Test IDs T-MHP-0035-POS, T-MHP-0035-NEG, T-MHP-0035-AUTH with command and observed results.
- AC checklist (pass/fail with evidence), unresolved gaps, rollback note.
- If blocked, do not bypass dependencies or gate; record the blocker in CSV and stop.

**Story spec:** [`stories/MHP-0035.md`](../../stories/MHP-0035.md).


## V2 product regression — 2026-10-30
Seller web onboarding steps must preserve draft on back navigation and show conditional agricultural/NA/flat fields with document upload progress.

- `REG-MHP-0035-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0035-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 launch-readiness contract addendum
- **Target:** `apps/web/src/features/seller/SellerRoleStep.tsx` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Build seller role web form (inspect repo and approved contract).`.
- **Output:** `Form shows conditional fields and draft/resume state`.
- **Risk:** No implementation evidence; validate against real repository before editing | Updated regression tests not executed
- **Strong acceptance:** AC1 Given a correctly authorized actor and valid prerequisites, when build seller role web form is executed, then form shows conditional fields and draft/resume state | AC2 Given invalid or contradictory input, when the operation is attempted, then reject submit with missing role-specific field | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in apps/web/src/features/seller/SellerRoleStep.tsx is covered by a focused passing positive, negative and access-control/review test with attached evidence; AC5 (marketplace regression): Seller web onboarding steps must preserve draft on back navigation and show conditional agricultural/NA/flat fields with document upload progress.
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
