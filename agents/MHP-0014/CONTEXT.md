# Context capsule — MHP-0014

Project: Maharashtra-first property and land SaaS, Pune/PCMC pilot. Next.js web, React Native mobile, ASP.NET Core + Hot Chocolate GraphQL, EF Core, SQL Server/Azure SQL and Azure hosting.

Epic objective: Solution architecture and repository conventions — Version contracts and keep one modular-monolith backend with distinct web/mobile clients.

Single target: `docs/architecture/ENVIRONMENT_MATRIX.md`. Required effect: Local, staging and production secrets and storage are isolated. Invalid case: Reject production credentials in checked-in config.

Dependencies: `MHP-0012`, `MHP-0013`. Entry gate: G00.

Data integrity: never conflate a property record with listing/seller. Keep district/taluka/village/urban locality plus survey/Gat/CTS provenance. Sensitive documents are restricted by ownership, purpose and reviewer role. Any title or litigation assessment is a limited evidence-backed review, not a government-certified clean-title assertion.

Assumptions to verify in repository: exact file paths, service namespaces, EF Core migration state, GraphQL schema, test runner and currently approved integration rights. Treat this file as a design brief, not code inspection evidence.

## V3 interoperability capsule
Implement `docs/architecture/ENVIRONMENT_MATRIX.md` as an isolated contract-driven slice. Never claim a government data source is complete or licensed; protect private listing/evidence fields. Include typed GraphQL/client parity test when story touches the customer experience. Stop at G00 unless approval is recorded.
