# Minimal context capsule — MHP-0306

## Domain and architecture
Maharashtra-first marketplace, pilot Pune/PCMC. Property vs Listing vs Parcel vs Seller vs SourceEvidence are distinct. Proposed monorepo: `services/api` for .NET 8 + Hot Chocolate + EF Core + SQL Server; `apps/web` Next.js; `apps/mobile` React Native; `contracts/graphql` generated types; Azure deployment. Paths are proposals until actual repository inspection.

## Do not forget
- Official land record existence **is not** guaranteed title clearance; no litigation court search has universal coverage.
- For market analytics registered-sale, asking-price and ASR guideline rates are separate metrics; transaction source licence and completeness must be approved.
- Masks for owner contact, uploaded documents, legal opinion and personally identifiable information apply to every API projection.
- Failed external data source shows Unavailable/NeedsReview; never zero transactions or clean-title.
- JWT session and tenant ownership enforced at resolver and DB layer; never solely hide buttons in the client.

## This story
- Title: Assemble human-approved GA versus limited pilot launch certificate
- Hard predecessors: MHP-0305;MHP-0252;MHP-0258;MHP-0264;MHP-0270;MHP-0276;MHP-0282;MHP-0288;MHP-0294;MHP-0300;MHP-0210;MHP-0240
- Entry gate: G10
- Input contract: `GateEvidence(sourceRights,tests,security,legal,performance)`
- Output contract: `Decision`
- Target: `release/GO_NO_GO.md`
- Behavior: Pilot permitted only within approved scope; GA requires all agreed exit criteria and UAT artifacts. Implement only the declared file/contract plus its closest tests.
- Fallback: Actual repository paths, provider licences and credentials unverified; human gate approval pending. No code executed.
- Source-of-truth evidence: `backlog/stories.csv` plus approved gate file, not this brief.
