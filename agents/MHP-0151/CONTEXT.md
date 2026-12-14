# Context capsule — MHP-0151

Project: Maharashtra-first property and land SaaS, Pune/PCMC pilot. Next.js web, React Native mobile, ASP.NET Core + Hot Chocolate GraphQL, EF Core, SQL Server/Azure SQL and Azure hosting.

Epic objective: Operational telemetry and immutable audit trails — Trace API behavior, security-sensitive events and user impact.

Single target: `services/api/Infrastructure/Telemetry/CorrelationMiddleware.cs`. Required effect: Every API request has validated trace and correlation IDs. Invalid case: Reject unbounded client correlation header.

Dependencies: `MHP-0020`, `MHP-0030`. Entry gate: G02.

Data integrity: never conflate a property record with listing/seller. Keep district/taluka/village/urban locality plus survey/Gat/CTS provenance. Sensitive documents are restricted by ownership, purpose and reviewer role. Any title or litigation assessment is a limited evidence-backed review, not a government-certified clean-title assertion.

Assumptions to verify in repository: exact file paths, service namespaces, EF Core migration state, GraphQL schema, test runner and currently approved integration rights. Treat this file as a design brief, not code inspection evidence.

## V3 interoperability capsule
Implement `services/api/Infrastructure/Telemetry/CorrelationMiddleware.cs` as an isolated contract-driven slice. Never claim a government data source is complete or licensed; protect private listing/evidence fields. Include typed GraphQL/client parity test when story touches the customer experience. Stop at G02 unless approval is recorded.
