# Context capsule — MHP-0040

Project: Maharashtra-first property and land SaaS, Pune/PCMC pilot. Next.js web, React Native mobile, ASP.NET Core + Hot Chocolate GraphQL, EF Core, SQL Server/Azure SQL and Azure hosting.

Epic objective: Buyer intent and saved preferences — Buyer preferences for purchase/rent, geography, budget and configuration.

Single target: `services/api/Modules/Buyer/SavedSearch.cs`. Required effect: Multiple named preferences can be stored with deduplication. Invalid case: Reject duplicate saved-search name within owner.

Dependencies: `MHP-0039`. Entry gate: G03.

Data integrity: never conflate a property record with listing/seller. Keep district/taluka/village/urban locality plus survey/Gat/CTS provenance. Sensitive documents are restricted by ownership, purpose and reviewer role. Any title or litigation assessment is a limited evidence-backed review, not a government-certified clean-title assertion.

Assumptions to verify in repository: exact file paths, service namespaces, EF Core migration state, GraphQL schema, test runner and currently approved integration rights. Treat this file as a design brief, not code inspection evidence.

## V3 interoperability capsule
Implement `services/api/Modules/Buyer/SavedSearch.cs` as an isolated contract-driven slice. Never claim a government data source is complete or licensed; protect private listing/evidence fields. Include typed GraphQL/client parity test when story touches the customer experience. Stop at G03 unless approval is recorded.
