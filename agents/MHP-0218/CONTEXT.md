# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0218

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Mobile parity with web: declared property data, optional photos, contact opt-in, resumable draft; no title/ID/deed upload gate.

**Latest acceptance:** Given permissions denied, when seller saves without photos/documents, then progress succeeds. Given offline save, when reconnected, then no auto-publication without explicit consent. No verified claim before staff review.

**Latest hard dependencies:** MHP-0217;MHP-0167;MHP-0439

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Minimal context — MHP-0218
- Product: Maharashtra-first buyer/seller discovery for land, flats and commercial property, web + React Native.
- Story outcome: Step and backend validation parity across land/flat/commercial, save drafts and upload.
- Failure/negative: Denied camera/photo permission allows file picker or later upload.
- API/model: MobileSellerWizard.
- Depends on: MHP-0217, MHP-0167.
- Data truth: registered consideration, ASR guidance and listing ask are distinct; count only qualifying deeds with verified jurisdiction/time.
- Trust truth: government-record evidence is not legal certification; source and scope must be transparent.
- Inspect the real repo, do not assume this planned path exists.
- Official reference: https://mahabhumi.gov.in/mahabhumilink | competitor benchmark: https://www.nobroker.in/apps/

## V3 interoperability capsule
Implement `apps/mobile/src/features/seller/SellerWizard.tsx` as an isolated contract-driven slice. Never claim a government data source is complete or licensed; protect private listing/evidence fields. Include typed GraphQL/client parity test when story touches the customer experience. Stop at G08 unless approval is recorded.
