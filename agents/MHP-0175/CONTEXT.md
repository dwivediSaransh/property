# Context capsule — MHP-0175

Project: Maharashtra-first property and land SaaS, Pune/PCMC pilot. Next.js web, React Native mobile, ASP.NET Core + Hot Chocolate GraphQL, EF Core, SQL Server/Azure SQL and Azure hosting.

Epic objective: GraphQL contract, pagination and client SDK — Establish schema-first typed boundaries for Hot Chocolate and clients.

Single target: `.github/workflows/graphql-contract.yml`. Required effect: CI detects breaking schema and generated client type drift. Invalid case: Reject unreviewed breaking GraphQL field deletion.

Dependencies: `MHP-0174`. Entry gate: G02.

Data integrity: never conflate a property record with listing/seller. Keep district/taluka/village/urban locality plus survey/Gat/CTS provenance. Sensitive documents are restricted by ownership, purpose and reviewer role. Any title or litigation assessment is a limited evidence-backed review, not a government-certified clean-title assertion.

Assumptions to verify in repository: exact file paths, service namespaces, EF Core migration state, GraphQL schema, test runner and currently approved integration rights. Treat this file as a design brief, not code inspection evidence.

## V3 interoperability capsule
Implement `.github/workflows/graphql-contract.yml` as an isolated contract-driven slice. Never claim a government data source is complete or licensed; protect private listing/evidence fields. Include typed GraphQL/client parity test when story touches the customer experience. Stop at G02 unless approval is recorded.
