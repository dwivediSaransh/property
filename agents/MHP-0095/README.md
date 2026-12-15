# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0095

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Review UI compares declared location/area/role against official RoR facts gathered by trained researchers; unresolved name/area mismatches remain flagged.

**Latest acceptance:** Given record matched to parcel, when reviewed, then show source, date, basis and differences. Given unknown or contradictory record, then no positive title status. Seller is never prompted to provide 7/12.

**Latest hard dependencies:** MHP-0094

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Coding agent execution package — MHP-0095

**Load only this file, `CONTEXT.md`, `TESTS.md` and the referenced story.** Avoid loading the entire 306-story backlog into a small context model.

## Assignment
**Title:** Build RoR evidence comparison screen
**Epic:** EP-18 | **Wave:** 28 | **Sprint:** S05 | **Status:** Not Started
**Owner:** Frontend Engineer | **Budget:** 50 minutes total (25 min implementation, 25 min test/review)

**Hard predecessors:** `MHP-0094`
**Entry gate:** G04 (human approval required if applicable)
**External decision:** Authorized source access/manual upload only; official API access is not assumed

## Stop/go checks — before editing
1. Fetch current branch and HEAD SHA. Confirm target path and repo architecture; remote and local code may differ.
2. Check every predecessor's Done evidence in `backlog/stories.csv`; if not satisfied, STOP and report Blocked.
3. Check `governance/stage_gates.csv` for approved entry gate. Pending gate means STOP.
4. Check access rights/legal privacy constraints relevant to this artifact. Do not invent official APIs.

## Exact work instruction
**Target path:** `apps/web/src/features/verification/RoRComparison.tsx` (planned only)
**Success:** Screen displays seller claim versus source-backed field and discrepancy.
**Failure case:** Reject auto-marking a match as conclusive ownership.

1. Inspect sibling client features and generated GraphQL types; do not invent endpoints.
2. Build the smallest typed UI or localization change in `apps/web/src/features/verification/RoRComparison.tsx`; consume existing shared components.
3. On valid input or interaction: Screen displays seller claim versus source-backed field and discrepancy.
4. On invalid state or a failed network call: Reject auto-marking a match as conclusive ownership; keep client data unchanged or rollback optimistically.
5. Add a focused component or contract test for happy, invalid and unauthorized states; capture screenshot only if UI changed.

## What to return
- Summary of change, list of files actually modified, branch/commit SHA.
- Test IDs T-MHP-0095-POS, T-MHP-0095-NEG, T-MHP-0095-AUTH with command and observed results.
- AC checklist (pass/fail with evidence), unresolved gaps, rollback note.
- If blocked, do not bypass dependencies or gate; record the blocker in CSV and stop.

**Story spec:** [`stories/MHP-0095.md`](../../stories/MHP-0095.md).


## V2 product regression — 2026-10-30
Compare owner names, shares, survey scope and mutation chronology; present mismatches without making a binary title-clear assertion.

- `REG-MHP-0095-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0095-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 launch-readiness contract addendum
- **Target:** `apps/web/src/features/verification/RoRComparison.tsx` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Build RoR evidence comparison screen (inspect repo and approved contract).`.
- **Output:** `Screen displays seller claim versus source-backed field and discrepancy`.
- **Risk:** Authorized source access/manual upload only; official API access is not assumed | Updated regression tests not executed; V3 executable cross-layer and retry regression not yet run
- **Strong acceptance:** AC1 Given a correctly authorized actor and valid prerequisites, when build ror evidence comparison screen is executed, then screen displays seller claim versus source-backed field and discrepancy | AC2 Given invalid or contradictory input, when the operation is attempted, then reject auto-marking a match as conclusive ownership | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in apps/web/src/features/verification/RoRComparison.tsx is covered by a focused passing positive, negative and access-control/review test with attached evidence; AC5 (marketplace regression): Compare owner names, shares, survey scope and mutation chronology; present mismatches without making a binary title-clear assertion. AC6-V3: Integration contract must be exercised against typed consumer or fake external source; assert unavailable and access-denied states on web/native as applicable. AC7-V3: no unapproved government feed or unsupported verified/title/litigation claim; record actual proof before Done.
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
