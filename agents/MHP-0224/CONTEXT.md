# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0224

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Separate record located, parcel match, physical visit, authority, court search scope, professional opinion; NotAssessed/InProgress/Matched/Discrepancy/Inconclusive/Unavailable.

**Latest acceptance:** Given only a physical visit, then title=NotAssessed. Given only RoR, then title is not auto-clear. Given limited case search, then no-litigation false positive prohibited. Staff evidence and reviewer must be recorded.

**Latest hard dependencies:** MHP-0223;MHP-0437

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Minimal context — MHP-0224
- Product: Maharashtra-first buyer/seller discovery for land, flats and commercial property, web + React Native.
- Story outcome: Separate seller identity, authority, parcel, RoR, deeds, RERA, court and reviewer checks.
- Failure/negative: Conflicting evidence blocks affirmative summary; no single legal-clean flag.
- API/model: VerificationComponents.
- Depends on: MHP-0223.
- Data truth: registered consideration, ASR guidance and listing ask are distinct; count only qualifying deeds with verified jurisdiction/time.
- Trust truth: government-record evidence is not legal certification; source and scope must be transparent.
- Inspect the real repo, do not assume this planned path exists.
- Official reference: https://mahabhumi.gov.in/mahabhumilink | competitor benchmark: https://www.nobroker.in/apps/

## V3 interoperability capsule
Implement `services/verification/VerificationComponents.cs` as an isolated contract-driven slice. Never claim a government data source is complete or licensed; protect private listing/evidence fields. Include typed GraphQL/client parity test when story touches the customer experience. Stop at G07 unless approval is recorded.
