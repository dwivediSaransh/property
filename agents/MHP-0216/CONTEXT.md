# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0216

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Five steps: role+contact; location/parcel clues; property details; photos optional; preview+consent. Show separate platform research status after submission.

**Latest acceptance:** Given seller supplies no documents, when completing wizard, then listing can enter moderation. Given missing photo, seller can still save draft. Given seller not assessed, listing must not show verified badge.

**Latest hard dependencies:** MHP-0215;MHP-0034;MHP-0050;MHP-0439

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Minimal context — MHP-0216
- Product: Maharashtra-first buyer/seller discovery for land, flats and commercial property, web + React Native.
- Story outcome: Role > location/parcel > category fields > media/evidence > review/submit with draft autosave.
- Failure/negative: Draft survives navigation; blocked seller authority prevents publish.
- API/model: SellerWizard.
- Depends on: MHP-0215, MHP-0034, MHP-0050.
- Data truth: registered consideration, ASR guidance and listing ask are distinct; count only qualifying deeds with verified jurisdiction/time.
- Trust truth: government-record evidence is not legal certification; source and scope must be transparent.
- Inspect the real repo, do not assume this planned path exists.
- Official reference: https://mahabhumi.gov.in/mahabhumilink | competitor benchmark: https://www.nobroker.in/apps/

## V3 interoperability capsule
Implement `apps/web/src/features/seller/SellerWizard.tsx` as an isolated contract-driven slice. Never claim a government data source is complete or licensed; protect private listing/evidence fields. Include typed GraphQL/client parity test when story touches the customer experience. Stop at G08 unless approval is recorded.
