# Context capsule — MHP-0069

Project: Maharashtra-first property and land SaaS, Pune/PCMC pilot. Next.js web, React Native mobile, ASP.NET Core + Hot Chocolate GraphQL, EF Core, SQL Server/Azure SQL and Azure hosting.

Epic objective: Swipe cards and saved property actions — Gesture-based discovery with accessible alternatives and idempotent events.

Single target: `services/api/Modules/Matching/SavedListingsQuery.cs`. Required effect: User can retrieve own saved published listings with pagination. Invalid case: Reject access to another account's saves.

Dependencies: `MHP-0067`, `MHP-0068`. Entry gate: G05.

Data integrity: never conflate a property record with listing/seller. Keep district/taluka/village/urban locality plus survey/Gat/CTS provenance. Sensitive documents are restricted by ownership, purpose and reviewer role. Any title or litigation assessment is a limited evidence-backed review, not a government-certified clean-title assertion.

Assumptions to verify in repository: exact file paths, service namespaces, EF Core migration state, GraphQL schema, test runner and currently approved integration rights. Treat this file as a design brief, not code inspection evidence.

## V3 interoperability capsule
Implement `services/api/Modules/Matching/SavedListingsQuery.cs` as an isolated contract-driven slice. Never claim a government data source is complete or licensed; protect private listing/evidence fields. Include typed GraphQL/client parity test when story touches the customer experience. Stop at G05 unless approval is recorded.
