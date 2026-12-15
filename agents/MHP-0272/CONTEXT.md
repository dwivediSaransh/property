# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0272

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Record provider, researcher, source terms, file hash, purpose, access permissions, retention, redaction and review history.

**Latest acceptance:** Given staff-stored lawful evidence, then full provenance tracked. Given expired/forbidden purpose, then commercial analytics export prevented. Given public viewer, then raw identity/docs withheld.

**Latest hard dependencies:** MHP-0271;MHP-0431

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Minimal context capsule — MHP-0272

## Domain and architecture
Maharashtra-first marketplace, pilot Pune/PCMC. Property vs Listing vs Parcel vs Seller vs SourceEvidence are distinct. Proposed monorepo: `services/api` for .NET 8 + Hot Chocolate + EF Core + SQL Server; `apps/web` Next.js; `apps/mobile` React Native; `contracts/graphql` generated types; Azure deployment. Paths are proposals until actual repository inspection.

## Do not forget
- Official land record existence **is not** guaranteed title clearance; no litigation court search has universal coverage.
- For market analytics registered-sale, asking-price and ASR guideline rates are separate metrics; transaction source licence and completeness must be approved.
- Masks for owner contact, uploaded documents, legal opinion and personally identifiable information apply to every API projection.
- Failed external data source shows Unavailable/NeedsReview; never zero transactions or clean-title.
- JWT session and tenant ownership enforced at resolver and DB layer; never solely hide buttons in the client.

## This story
- Title: Build custody chain and reviewer evidence assignment
- Hard predecessors: MHP-0271
- Entry gate: G08
- Input contract: `Assign(caseId,evidenceId,reviewerId)`
- Output contract: `Assignment`
- Target: `services/api/Application/Verification/AssignReviewEvidence.cs`
- Behavior: Evidence is attributable to a case, uploader, source, hash and verifier. Implement only the declared file/contract plus its closest tests.
- Fallback: Actual repository paths, provider licences and credentials unverified; human gate approval pending. No code executed.
- Source-of-truth evidence: `backlog/stories.csv` plus approved gate file, not this brief.
