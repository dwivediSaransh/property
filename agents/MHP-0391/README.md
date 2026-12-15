# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0391

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Willingness to sell is separate from record ownership; owner/agent voluntarily opts in with contact channel and privacy settings.

**Latest acceptance:** Given self-declared interested seller, opt-in stores interest without document uploads. Given public land record containing holder name, never create unsolicited seller account or lead. Unverified authority label persists.

**Latest hard dependencies:** MHP-0289;MHP-0357;MHP-0427

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# MHP-0391 — Define seller intent opt-in and authority contract

**Epic:** EP-68 | **Sprint:** S28 | **Priority:** P0 | **Status:** Not Started
**One story <=60 minutes, split into MHT-0781 implementation (~30m), MHT-0782 tests/review (~30m).**
**Start here:** read `CONTEXT.md` then `CONTRACTS.md`, `IMPLEMENTATION.md`, `TESTS.md`, the two upstream stories in the CSV and your exact project's conventions.

## Outcome / narrow scope
seller interest status willing/open/later and consent/matching rules.

## Work is blocked until prerequisites have verified Done status
- [ ] MHP-0289: completed CI evidence and consumer contract reviewed
- [ ] MHP-0357: completed CI evidence and consumer contract reviewed
- [ ] External source/data rights checked; synthetic-only development allowed when rights not granted.
- [ ] Verify real repository paths before editing; proposed path **src/api/Features/SellerIntent/DefineSellerIntentOptInAndAuthorityContract.cs** may not yet exist.

## Stop conditions
Stop and report an explicit blocker if missing repository, credentials, API entitlements, source rights, society identity, cadastral boundary or stakeholder approval. **Never assume you may scrape any IGR or Google portal.**

## Acceptance
AC1 Given approved synthetic fixtures and completed predecessors, when define seller intent opt-in and authority contract, then Owner or authorized agent explicitly opts in before any lead publication.
- AC2 Given rejected or incomplete evidence, then Land registry holder never auto-marked willing-to-sell.
- AC3 Given unauthorized, unconsented or expired rights, then return FORBIDDEN or DATA_UNAVAILABLE with no raw personal/paid data.
- AC4 V5-T0391-P/N/A/R prove positive, negative, authorization and rollback behavior; independent reviewer records evidence.

## What to deliver
A narrow PR, test evidence V5-T0391, changed-path list from git, review of missing/null/access-control behavior, and an honest implementation status. Don't mark Done on plan alone.


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
