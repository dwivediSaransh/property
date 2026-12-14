# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0231

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Buyer may request additional platform research and report a mismatch; request routes to staff and does not pressure owner to upload property papers.

**Latest acceptance:** Given buyer flags stale evidence, create new research ticket and acknowledgement. Given no seller attachments, ticket remains actionable for staff. Given unapproved records, status remains Unavailable.

**Latest hard dependencies:** MHP-0230;MHP-0438

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Minimal context — MHP-0231
- Product: Maharashtra-first buyer/seller discovery for land, flats and commercial property, web + React Native.
- Story outcome: Buyer can request more evidence; owner/reviewer receives case with SLA and audit.
- Failure/negative: Do not expose private identity data or allow repeated spam requests.
- API/model: requestVerificationReview.
- Depends on: MHP-0230.
- Data truth: registered consideration, ASR guidance and listing ask are distinct; count only qualifying deeds with verified jurisdiction/time.
- Trust truth: government-record evidence is not legal certification; source and scope must be transparent.
- Inspect the real repo, do not assume this planned path exists.
- Official reference: https://mahabhumi.gov.in/mahabhumilink | competitor benchmark: https://www.nobroker.in/apps/

## V3 interoperability capsule
Implement `services/api/GraphQL/ReviewRequestMutation.cs` as an isolated contract-driven slice. Never claim a government data source is complete or licensed; protect private listing/evidence fields. Include typed GraphQL/client parity test when story touches the customer experience. Stop at G07 unless approval is recorded.
