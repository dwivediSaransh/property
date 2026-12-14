# Context capsule — MHP-0091

Project: Maharashtra-first property and land SaaS, Pune/PCMC pilot. Next.js web, React Native mobile, ASP.NET Core + Hot Chocolate GraphQL, EF Core, SQL Server/Azure SQL and Azure hosting.

Epic objective: Maharashtra land RoR and urban property records — 7/12, 8A and urban property-card review with source provenance.

Single target: `services/api/Modules/LandRecords/LandRecordType.cs`. Required effect: RoR 7/12, 8A, mutation extract and property card have distinct metadata. Invalid case: Reject using a rural 7/12 as an urban property-card equivalent.

Dependencies: `MHP-0010`, `MHP-0025`, `MHP-0090`. Entry gate: G04.

Data integrity: never conflate a property record with listing/seller. Keep district/taluka/village/urban locality plus survey/Gat/CTS provenance. Sensitive documents are restricted by ownership, purpose and reviewer role. Any title or litigation assessment is a limited evidence-backed review, not a government-certified clean-title assertion.

Assumptions to verify in repository: exact file paths, service namespaces, EF Core migration state, GraphQL schema, test runner and currently approved integration rights. Treat this file as a design brief, not code inspection evidence.

## V3 interoperability capsule
Implement `services/api/Modules/LandRecords/LandRecordType.cs` as an isolated contract-driven slice. Never claim a government data source is complete or licensed; protect private listing/evidence fields. Include typed GraphQL/client parity test when story touches the customer experience. Stop at G04 unless approval is recorded.
