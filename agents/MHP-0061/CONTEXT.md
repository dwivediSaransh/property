# Context capsule — MHP-0061

Project: Maharashtra-first property and land SaaS, Pune/PCMC pilot. Next.js web, React Native mobile, ASP.NET Core + Hot Chocolate GraphQL, EF Core, SQL Server/Azure SQL and Azure hosting.

Epic objective: Discovery search and listing filters — Map and list retrieval respect publication, privacy and tenancy.

Single target: `services/api/Modules/Discovery/ListingFilters.cs`. Required effect: Filter supports city, locality, price, type, area, status and verified-evidence indicator. Invalid case: Reject invalid min/max filters.

Dependencies: `MHP-0045`, `MHP-0060`, `MHP-0175`. Entry gate: G05.

Data integrity: never conflate a property record with listing/seller. Keep district/taluka/village/urban locality plus survey/Gat/CTS provenance. Sensitive documents are restricted by ownership, purpose and reviewer role. Any title or litigation assessment is a limited evidence-backed review, not a government-certified clean-title assertion.

Assumptions to verify in repository: exact file paths, service namespaces, EF Core migration state, GraphQL schema, test runner and currently approved integration rights. Treat this file as a design brief, not code inspection evidence.

## V3 interoperability capsule
Implement `services/api/Modules/Discovery/ListingFilters.cs` as an isolated contract-driven slice. Never claim a government data source is complete or licensed; protect private listing/evidence fields. Include typed GraphQL/client parity test when story touches the customer experience. Stop at G05 unless approval is recorded.
