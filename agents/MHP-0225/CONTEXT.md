# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0225

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Resolver returns itemized official-source checks, last checked date, field observations if any, confidence and limits; no raw identity/court details.

**Latest acceptance:** Given guest requests property, then return summary only. Given no staff assessment, then show Not yet researched, not Verified. Given stale evidence, then prominently show stale or needs recheck.

**Latest hard dependencies:** MHP-0224;MHP-0089

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Minimal context — MHP-0225
- Product: Maharashtra-first buyer/seller discovery for land, flats and commercial property, web + React Native.
- Story outcome: Return case status, checkedAt, source/coverage, evidence links and allowed public fields.
- Failure/negative: Return redacted summary to guest; no vault links without authorized grant.
- API/model: verificationSummary.
- Depends on: MHP-0224, MHP-0089.
- Data truth: registered consideration, ASR guidance and listing ask are distinct; count only qualifying deeds with verified jurisdiction/time.
- Trust truth: government-record evidence is not legal certification; source and scope must be transparent.
- Inspect the real repo, do not assume this planned path exists.
- Official reference: https://mahabhumi.gov.in/mahabhumilink | competitor benchmark: https://www.nobroker.in/apps/

## V3 interoperability capsule
Implement `services/api/GraphQL/VerificationQueries.cs` as an isolated contract-driven slice. Never claim a government data source is complete or licensed; protect private listing/evidence fields. Include typed GraphQL/client parity test when story touches the customer experience. Stop at G07 unless approval is recorded.
