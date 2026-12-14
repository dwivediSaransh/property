# Minimal context — MHP-0213
- Product: Maharashtra-first buyer/seller discovery for land, flats and commercial property, web + React Native.
- Story outcome: Show budget, plot area, BHK for flats, use/NA status for land, possession/commercial type.
- Failure/negative: Land never requires BHK; incompatible chips clear with confirmation.
- API/model: PropertyFilter.
- Depends on: MHP-0212.
- Data truth: registered consideration, ASR guidance and listing ask are distinct; count only qualifying deeds with verified jurisdiction/time.
- Trust truth: government-record evidence is not legal certification; source and scope must be transparent.
- Inspect the real repo, do not assume this planned path exists.
- Official reference: https://mahabhumi.gov.in/mahabhumilink | competitor benchmark: https://www.nobroker.in/apps/

## V3 interoperability capsule
Implement `apps/web/src/features/search/PropertyFilterPanel.tsx` as an isolated contract-driven slice. Never claim a government data source is complete or licensed; protect private listing/evidence fields. Include typed GraphQL/client parity test when story touches the customer experience. Stop at G08 unless approval is recorded.
