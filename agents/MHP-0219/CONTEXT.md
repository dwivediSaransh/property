# Minimal context — MHP-0219
- Product: Maharashtra-first buyer/seller discovery for land, flats and commercial property, web + React Native.
- Story outcome: Trust cards, sold-rate coverage, image gallery, inquiry CTA and saved property.
- Failure/negative: Do not cache sensitive reviewer documents; handle missing market data.
- API/model: MobilePropertyDetail.
- Depends on: MHP-0218.
- Data truth: registered consideration, ASR guidance and listing ask are distinct; count only qualifying deeds with verified jurisdiction/time.
- Trust truth: government-record evidence is not legal certification; source and scope must be transparent.
- Inspect the real repo, do not assume this planned path exists.
- Official reference: https://mahabhumi.gov.in/mahabhumilink | competitor benchmark: https://www.nobroker.in/apps/

## V3 interoperability capsule
Implement `apps/mobile/src/features/property/PropertyDetail.tsx` as an isolated contract-driven slice. Never claim a government data source is complete or licensed; protect private listing/evidence fields. Include typed GraphQL/client parity test when story touches the customer experience. Stop at G08 unless approval is recorded.
