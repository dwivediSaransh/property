# Minimal context — MHP-0223
- Product: Maharashtra-first buyer/seller discovery for land, flats and commercial property, web + React Native.
- Story outcome: Separate verified, title review, litigation, sold rates and registration volume with status and evidence.
- Failure/negative: Unknown source cannot be transformed into positive or green badge.
- API/model: BuyerQuestionAnswer.
- Depends on: MHP-0127, MHP-0129, MHP-0210.
- Data truth: registered consideration, ASR guidance and listing ask are distinct; count only qualifying deeds with verified jurisdiction/time.
- Trust truth: government-record evidence is not legal certification; source and scope must be transparent.
- Inspect the real repo, do not assume this planned path exists.
- Official reference: https://mahabhumi.gov.in/mahabhumilink | competitor benchmark: https://www.nobroker.in/apps/

## V3 interoperability capsule
Implement `services/verification/BuyerQuestionAnswer.cs` as an isolated contract-driven slice. Never claim a government data source is complete or licensed; protect private listing/evidence fields. Include typed GraphQL/client parity test when story touches the customer experience. Stop at G07 unless approval is recorded.
