# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0268

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Agent/developer self-declares mandate or representation role; internal staff checks authority via permitted sources or lawful direct confirmation. No deed or mandate file mandatory in app.

**Latest acceptance:** Given no uploaded mandate, form submits with authority=Unconfirmed. Given reviewer did not verify representation, do not show authorized badge. Given impersonation complaint, suspend and investigate.

**Latest hard dependencies:** MHP-0267;MHP-0439

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Minimal context capsule — MHP-0268

## Domain and architecture
Maharashtra-first marketplace, pilot Pune/PCMC. Property vs Listing vs Parcel vs Seller vs SourceEvidence are distinct. Proposed monorepo: `services/api` for .NET 8 + Hot Chocolate + EF Core + SQL Server; `apps/web` Next.js; `apps/mobile` React Native; `contracts/graphql` generated types; Azure deployment. Paths are proposals until actual repository inspection.

## Do not forget
- Official land record existence **is not** guaranteed title clearance; no litigation court search has universal coverage.
- For market analytics registered-sale, asking-price and ASR guideline rates are separate metrics; transaction source licence and completeness must be approved.
- Masks for owner contact, uploaded documents, legal opinion and personally identifiable information apply to every API projection.
- Failed external data source shows Unavailable/NeedsReview; never zero transactions or clean-title.
- JWT session and tenant ownership enforced at resolver and DB layer; never solely hide buttons in the client.

## This story
- Title: Add agent mandate and builder authorization capture
- Hard predecessors: MHP-0267
- Entry gate: G04
- Input contract: `SubmitMandate(sellerId,listingId,evidenceId,expiry)`
- Output contract: `ReviewState`
- Target: `services/api/Application/Sellers/MandateEvidenceHandler.cs`
- Behavior: Agent/developer claims become PendingReview until evidence is checked. Implement only the declared file/contract plus its closest tests.
- Fallback: Actual repository paths, provider licences and credentials unverified; human gate approval pending. No code executed.
- Source-of-truth evidence: `backlog/stories.csv` plus approved gate file, not this brief.
