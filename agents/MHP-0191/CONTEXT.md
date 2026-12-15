# Minimal context — MHP-0191
- Product: Maharashtra-first buyer/seller discovery for land, flats and commercial property, web + React Native.
- Story outcome: Document IGR Index-II, ASR, direct deed and aggregate publication sources, districts, rights and official URLs.
- Failure/negative: Any unconfirmed source marked Unlicensed/Unavailable, never Connected.
- API/model: DataSourceCapability.
- Depends on: MHP-0007, MHP-0109.
- Data truth: registered consideration, ASR guidance and listing ask are distinct; count only qualifying deeds with verified jurisdiction/time.
- Trust truth: government-record evidence is not legal certification; source and scope must be transparent.
- Inspect the real repo, do not assume this planned path exists.
- Official reference: https://mahabhumi.gov.in/mahabhumilink | competitor benchmark: https://www.nobroker.in/apps/

## V3 interoperability capsule
Implement `docs/data/REGISTRATION_SOURCE_INVENTORY.md` as an isolated contract-driven slice. Never claim a government data source is complete or licensed; protect private listing/evidence fields. Include typed GraphQL/client parity test when story touches the customer experience. Stop at G04 unless approval is recorded.
