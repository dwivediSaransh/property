# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0216

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Five steps: role+contact; location/parcel clues; property details; photos optional; preview+consent. Show separate platform research status after submission.

**Latest acceptance:** Given seller supplies no documents, when completing wizard, then listing can enter moderation. Given missing photo, seller can still save draft. Given seller not assessed, listing must not show verified badge.

**Latest hard dependencies:** MHP-0215;MHP-0034;MHP-0050;MHP-0439

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Agent instructions — MHP-0216: Build five-step seller listing wizard web

**Read first:** `../../AGENTS.md`, `../../stories/MHP-0216.md`, `CONTEXT.md`, `TESTS.md`.
**Timebox:** 50 minutes. **Epic:** EP-40. **Gate:** G08.
**Required Done predecessors:** MHP-0215, MHP-0034, MHP-0050.

## Before coding
1. Inspect actual local/remote branch, latest SHA and existing path; repository is not connected here.
2. Validate every predecessor has Done evidence and the gate is human-approved. Otherwise return BLOCKED; do not write code.
3. Confirm lawful third-party data use and test only synthetic records.

## Implement exactly one scoped change in `apps/web/src/features/seller/SellerWizard.tsx`
- **Input/contract:** `SellerWizard`.
- **Success:** Role > location/parcel > category fields > media/evidence > review/submit with draft autosave.
- **Failure:** Draft survives navigation; blocked seller authority prevents publish.
- Backend: ensure tenancy auth/validated inputs/source lineage; UI: generated API types, labels, accessibility and fail-safe states.
- Keep change diff focused, review with existing style, never copy copyrighted competitor UI/assets.

## Return evidence
- Changed files (actual, not planned), branch/commit SHA and test commands/results.
- AC1–AC5 marked pass/fail with links, performance/privacy notes, unresolved blockers and rollback steps.
- **Never mark Done because this task document exists.**

## V3 launch-readiness contract addendum
- **Target:** `apps/web/src/features/seller/SellerWizard.tsx` (planned, not confirmed in user's repo).
- **Input:** `Existing bounded input for Build five-step seller listing wizard web (inspect repo and approved contract).`.
- **Output:** `Role > location/parcel > category fields > media/evidence > review/submit with draft autosave`.
- **Risk:** No live code or verified rights; requires branch/path reconciliation, gate approval and tested implementation; V3 executable cross-layer and retry regression not yet run
- **Strong acceptance:** AC1: Role > location/parcel > category fields > media/evidence > review/submit with draft autosave. AC2: Draft survives navigation; blocked seller authority prevents publish. AC3: unauthorized actor cannot access protected data or mutate a different tenant property. AC4: source/permission/coverage metadata is included when dependent on external data. AC5: focused positive, negative, authorization and offline/empty regressions reviewed. AC6-V3: Integration contract must be exercised against typed consumer or fake external source; assert unavailable and access-denied states on web/native as applicable. AC7-V3: no unapproved government feed or unsupported verified/title/litigation claim; record actual proof before Done.
- **Required evidence:** Test output, commit SHA, reviewer, actual changed paths, rollback note..
- **Technical details:** [IMPLEMENTATION.md](IMPLEMENTATION.md) with atomic steps, fixture contract, failure path, rollback.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
