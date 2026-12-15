# Context capsule — MHP-0056

Project: Maharashtra-first property and land SaaS, Pune/PCMC pilot. Next.js web, React Native mobile, ASP.NET Core + Hot Chocolate GraphQL, EF Core, SQL Server/Azure SQL and Azure hosting.

Epic objective: Maps, geocoding and parcel-aware location — Google Places and Maps licensing separated from parcel and official record claims.

Single target: `docs/integrations/GOOGLE_MAPS_POLICY.md`. Required effect: Policy records API product, storage limits, quotas and terms checks. Invalid case: Reject storing prohibited Places content indefinitely.

Dependencies: `MHP-0020`, `MHP-0025`. Entry gate: G04.

Data integrity: never conflate a property record with listing/seller. Keep district/taluka/village/urban locality plus survey/Gat/CTS provenance. Sensitive documents are restricted by ownership, purpose and reviewer role. Any title or litigation assessment is a limited evidence-backed review, not a government-certified clean-title assertion.

Assumptions to verify in repository: exact file paths, service namespaces, EF Core migration state, GraphQL schema, test runner and currently approved integration rights. Treat this file as a design brief, not code inspection evidence.

## V3 interoperability capsule
Implement `docs/integrations/GOOGLE_MAPS_POLICY.md` as an isolated contract-driven slice. Never claim a government data source is complete or licensed; protect private listing/evidence fields. Include typed GraphQL/client parity test when story touches the customer experience. Stop at G04 unless approval is recorded.
