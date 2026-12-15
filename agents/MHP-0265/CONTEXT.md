# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0265

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Owner/co-owner/agent/developer selects declared role and self-certifies authority; backoffice checks independently. Inform users of optional field access consent.

**Latest acceptance:** Given role selection without attachments, when saving, then onboarding works. Given unconfirmed agent role, then badge does not imply authority verified. No escalated staff privileges granted.

**Latest hard dependencies:** MHP-0034;MHP-0050;MHP-0233;MHP-0439

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Minimal context capsule — MHP-0265

## Domain and architecture
Maharashtra-first marketplace, pilot Pune/PCMC. Property vs Listing vs Parcel vs Seller vs SourceEvidence are distinct. Proposed monorepo: `services/api` for .NET 8 + Hot Chocolate + EF Core + SQL Server; `apps/web` Next.js; `apps/mobile` React Native; `contracts/graphql` generated types; Azure deployment. Paths are proposals until actual repository inspection.

## Do not forget
- Official land record existence **is not** guaranteed title clearance; no litigation court search has universal coverage.
- For market analytics registered-sale, asking-price and ASR guideline rates are separate metrics; transaction source licence and completeness must be approved.
- Masks for owner contact, uploaded documents, legal opinion and personally identifiable information apply to every API projection.
- Failed external data source shows Unavailable/NeedsReview; never zero transactions or clean-title.
- JWT session and tenant ownership enforced at resolver and DB layer; never solely hide buttons in the client.

## This story
- Title: Create owner-agent-developer role routing and copy
- Hard predecessors: MHP-0034;MHP-0050;MHP-0233
- Entry gate: G04
- Input contract: `RoleSelect(owner,agent,developer)`
- Output contract: `RoleFlow`
- Target: `apps/web/src/features/seller/SellerRoleEntry.tsx`
- Behavior: Role routes display required evidence checklist and honest marketing claims. Implement only the declared file/contract plus its closest tests.
- Fallback: Actual repository paths, provider licences and credentials unverified; human gate approval pending. No code executed.
- Source-of-truth evidence: `backlog/stories.csv` plus approved gate file, not this brief.
