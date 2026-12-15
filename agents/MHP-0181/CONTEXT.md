# Context capsule — MHP-0181

Project: Maharashtra-first property and land SaaS, Pune/PCMC pilot. Next.js web, React Native mobile, ASP.NET Core + Hot Chocolate GraphQL, EF Core, SQL Server/Azure SQL and Azure hosting.

Epic objective: Pune and PCMC controlled pilot operations — Run a limited lawful pilot with trained reviewers and explicit trial success metrics.

Single target: `docs/pilot/PILOT_COVERAGE.csv`. Required effect: Matrix identifies city, property types, property-law applicability and out-of-scope data. Invalid case: Reject scope outside approved Pune/PCMC geography.

Dependencies: `MHP-0130`, `MHP-0135`, `MHP-0140`, `MHP-0160`, `MHP-0165`, `MHP-0170`, `MHP-0180`. Entry gate: G09.

Data integrity: never conflate a property record with listing/seller. Keep district/taluka/village/urban locality plus survey/Gat/CTS provenance. Sensitive documents are restricted by ownership, purpose and reviewer role. Any title or litigation assessment is a limited evidence-backed review, not a government-certified clean-title assertion.

Assumptions to verify in repository: exact file paths, service namespaces, EF Core migration state, GraphQL schema, test runner and currently approved integration rights. Treat this file as a design brief, not code inspection evidence.

## V3 interoperability capsule
Implement `docs/pilot/PILOT_COVERAGE.csv` as an isolated contract-driven slice. Never claim a government data source is complete or licensed; protect private listing/evidence fields. Include typed GraphQL/client parity test when story touches the customer experience. Stop at G09 unless approval is recorded.
