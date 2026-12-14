# Minimal context — MHP-0195
- Product: Maharashtra-first buyer/seller discovery for land, flats and commercial property, web + React Native.
- Story outcome: Link each numeric result to source ID, evidence digest, retrieval date and reviewer.
- Failure/negative: Reject metrics without evidence provenance or permitted usage.
- API/model: SourceEvidence.
- Depends on: MHP-0194.
- Data truth: registered consideration, ASR guidance and listing ask are distinct; count only qualifying deeds with verified jurisdiction/time.
- Trust truth: government-record evidence is not legal certification; source and scope must be transparent.
- Inspect the real repo, do not assume this planned path exists.
- Official reference: https://mahabhumi.gov.in/mahabhumilink | competitor benchmark: https://www.nobroker.in/apps/

## V3 interoperability capsule
Implement `services/market/SourceEvidence.cs` as an isolated contract-driven slice. Never claim a government data source is complete or licensed; protect private listing/evidence fields. Include typed GraphQL/client parity test when story touches the customer experience. Stop at G04 unless approval is recorded.
