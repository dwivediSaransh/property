# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0233

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Allow buyer inquiry to opted-in seller on moderated listing even if independent research pending; status stays visible. Do not assert seller is legal owner.

**Latest acceptance:** Given active moderated seller-consented listing, when buyer inquires, then privacy-safe contact routed. Given research pending, inquiry allowed but status shown. Given seller opted out or listing suspended, then reject.

**Latest hard dependencies:** MHP-0076;MHP-0129;MHP-0222;MHP-0232;MHP-0427

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Minimal context — MHP-0233
- Product: Maharashtra-first buyer/seller discovery for land, flats and commercial property, web + React Native.
- Story outcome: Use authenticated role, seller authority, moderation, opt-in and rate limiting.
- Failure/negative: Unpublished, suspended or unverified-authority listing cannot expose seller PII.
- API/model: ContactEligibility.
- Depends on: MHP-0076, MHP-0129, MHP-0222, MHP-0232.
- Data truth: registered consideration, ASR guidance and listing ask are distinct; count only qualifying deeds with verified jurisdiction/time.
- Trust truth: government-record evidence is not legal certification; source and scope must be transparent.
- Inspect the real repo, do not assume this planned path exists.
- Official reference: https://mahabhumi.gov.in/mahabhumilink | competitor benchmark: https://www.nobroker.in/apps/

## V3 interoperability capsule
Implement `services/contact/ContactEligibility.cs` as an isolated contract-driven slice. Never claim a government data source is complete or licensed; protect private listing/evidence fields. Include typed GraphQL/client parity test when story touches the customer experience. Stop at G08 unless approval is recorded.
