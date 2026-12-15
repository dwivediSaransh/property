# Minimal context — MHP-0211
- Product: Maharashtra-first buyer/seller discovery for land, flats and commercial property, web + React Native.
- Story outcome: Define buyer search > detail > contact and seller draft > review > publish on web/native.
- Failure/negative: Guests may search but restricted contact/review routes are gated.
- API/model: NavigationContract.
- Depends on: MHP-0065, MHP-0166, MHP-0149.
- Data truth: registered consideration, ASR guidance and listing ask are distinct; count only qualifying deeds with verified jurisdiction/time.
- Trust truth: government-record evidence is not legal certification; source and scope must be transparent.
- Inspect the real repo, do not assume this planned path exists.
- Official reference: https://mahabhumi.gov.in/mahabhumilink | competitor benchmark: https://www.nobroker.in/apps/

## V3 interoperability capsule
Implement `docs/ux/BUY_SELL_NAVIGATION_MAP.md` as an isolated contract-driven slice. Never claim a government data source is complete or licensed; protect private listing/evidence fields. Include typed GraphQL/client parity test when story touches the customer experience. Stop at G08 unless approval is recorded.
