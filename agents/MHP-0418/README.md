# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0418

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Buyers submit wanted localities; willing sellers register with self-declared role and explicit consent. No title documents requested.

**Latest acceptance:** Given seller has no attachments, when opting in, then interest active with declared/unconfirmed role. Given consent withdrawn, alerts stop. Offline drafts never send until confirmed.

**Latest hard dependencies:** MHP-0417;MHP-0395;MHP-0439

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# MHP-0418 — Build native wanted request and private seller onboarding

**Epic:** EP-72 | **Sprint:** S32 | **Priority:** P0 | **Status:** Not Started
**One story <=60 minutes, split into MHT-0835 implementation (~30m), MHT-0836 tests/review (~30m).**
**Start here:** read `CONTEXT.md` then `CONTRACTS.md`, `IMPLEMENTATION.md`, `TESTS.md`, the two upstream stories in the CSV and your exact project's conventions.

## Outcome / narrow scope
seller opt-in and buyer buyer-wanted wizard state sync.

## Work is blocked until prerequisites have verified Done status
- [ ] MHP-0417: completed CI evidence and consumer contract reviewed
- [ ] MHP-0417: completed CI evidence and consumer contract reviewed
- [ ] MHP-0395: completed CI evidence and consumer contract reviewed
- [ ] External source/data rights checked; synthetic-only development allowed when rights not granted.
- [ ] Verify real repository paths before editing; proposed path **apps/mobile/src/features/market/BuildNativeWantedRequestAndPrivateSellerOnboarding.tsx** may not yet exist.

## Stop conditions
Stop and report an explicit blocker if missing repository, credentials, API entitlements, source rights, society identity, cadastral boundary or stakeholder approval. **Never assume you may scrape any IGR or Google portal.**

## Acceptance
AC1 Given approved synthetic fixtures and completed predecessors, when build native wanted request and private seller onboarding, then Draft and consent state sync across web/native identity.
- AC2 Given rejected or incomplete evidence, then Offline draft does not auto-publish without explicit consent.
- AC3 Given unauthorized, unconsented or expired rights, then return FORBIDDEN or DATA_UNAVAILABLE with no raw personal/paid data.
- AC4 V5-T0418-P/N/A/R prove positive, negative, authorization and rollback behavior; independent reviewer records evidence.

## What to deliver
A narrow PR, test evidence V5-T0418, changed-path list from git, review of missing/null/access-control behavior, and an honest implementation status. Don't mark Done on plan alone.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
