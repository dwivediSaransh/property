# Minimal context — MHP-0201
- Product: Maharashtra-first buyer/seller discovery for land, flats and commercial property, web + React Native.
- Story outcome: Normalize registered sale consideration per sq m, sq ft and guntha by parcel type.
- Failure/negative: Reject carpet/plot area mixing, zero area, non-sale and materially different rights.
- API/model: ComparableRules.
- Depends on: MHP-0024, MHP-0057, MHP-0200.
- Data truth: registered consideration, ASR guidance and listing ask are distinct; count only qualifying deeds with verified jurisdiction/time.
- Trust truth: government-record evidence is not legal certification; source and scope must be transparent.
- Inspect the real repo, do not assume this planned path exists.
- Official reference: https://mahabhumi.gov.in/mahabhumilink | competitor benchmark: https://www.nobroker.in/apps/

## V3 interoperability capsule
Implement `services/market/ComparableRules.cs` as an isolated contract-driven slice. Never claim a government data source is complete or licensed; protect private listing/evidence fields. Include typed GraphQL/client parity test when story touches the customer experience. Stop at G04 unless approval is recorded.
