# Context capsule — MHP-0049

Project: Maharashtra-first property and land SaaS, Pune/PCMC pilot. Next.js web, React Native mobile, ASP.NET Core + Hot Chocolate GraphQL, EF Core, SQL Server/Azure SQL and Azure hosting.

Epic objective: Conditional property-specific listing forms — Typed property fields and versioned dynamic rules, not a single generic form.

Single target: `services/api/Modules/Forms/Policies/CommercialFields.cs`. Required effect: Shop, office and warehouse policy captures area, access, utility and permitted use. Invalid case: Reject missing mandatory occupancy declaration.

Dependencies: `MHP-0047`, `MHP-0048`. Entry gate: G04.

Data integrity: never conflate a property record with listing/seller. Keep district/taluka/village/urban locality plus survey/Gat/CTS provenance. Sensitive documents are restricted by ownership, purpose and reviewer role. Any title or litigation assessment is a limited evidence-backed review, not a government-certified clean-title assertion.

Assumptions to verify in repository: exact file paths, service namespaces, EF Core migration state, GraphQL schema, test runner and currently approved integration rights. Treat this file as a design brief, not code inspection evidence.

## V3 interoperability capsule
Implement `services/api/Modules/Forms/Policies/CommercialFields.cs` as an isolated contract-driven slice. Never claim a government data source is complete or licensed; protect private listing/evidence fields. Include typed GraphQL/client parity test when story touches the customer experience. Stop at G04 unless approval is recorded.
