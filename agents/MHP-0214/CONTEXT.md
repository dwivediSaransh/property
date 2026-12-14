# Minimal context — MHP-0214
- Product: Maharashtra-first buyer/seller discovery for land, flats and commercial property, web + React Native.
- Story outcome: Map and results list share query/filter/sort state and stable deep-link URL.
- Failure/negative: Handle stale network responses and approximate location masking.
- API/model: DiscoveryState.
- Depends on: MHP-0213.
- Data truth: registered consideration, ASR guidance and listing ask are distinct; count only qualifying deeds with verified jurisdiction/time.
- Trust truth: government-record evidence is not legal certification; source and scope must be transparent.
- Inspect the real repo, do not assume this planned path exists.
- Official reference: https://mahabhumi.gov.in/mahabhumilink | competitor benchmark: https://www.nobroker.in/apps/

## V3 interoperability capsule
Implement `apps/web/src/features/search/DiscoveryShell.tsx` as an isolated contract-driven slice. Never claim a government data source is complete or licensed; protect private listing/evidence fields. Include typed GraphQL/client parity test when story touches the customer experience. Stop at G08 unless approval is recorded.
