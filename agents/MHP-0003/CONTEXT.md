# Context capsule — MHP-0003

Project: Maharashtra-first property and land SaaS, Pune/PCMC pilot. Next.js web, React Native mobile, ASP.NET Core + Hot Chocolate GraphQL, EF Core, SQL Server/Azure SQL and Azure hosting.

Epic objective: Program governance and stage-gate control — Approve scope, roles, pilot boundaries and audit trail before build.

Single target: `docs/governance/STAGE_GATE_POLICY.md`. Required effect: Each gate has criteria, evidence link and explicit approval requirement. Invalid case: Reject automatic gate approval from task completion.

Dependencies: `MHP-0001`. Entry gate: NONE.

Data integrity: never conflate a property record with listing/seller. Keep district/taluka/village/urban locality plus survey/Gat/CTS provenance. Sensitive documents are restricted by ownership, purpose and reviewer role. Any title or litigation assessment is a limited evidence-backed review, not a government-certified clean-title assertion.

Assumptions to verify in repository: exact file paths, service namespaces, EF Core migration state, GraphQL schema, test runner and currently approved integration rights. Treat this file as a design brief, not code inspection evidence.

## V3 interoperability capsule
Implement `docs/governance/STAGE_GATE_POLICY.md` as an isolated contract-driven slice. Never claim a government data source is complete or licensed; protect private listing/evidence fields. Include typed GraphQL/client parity test when story touches the customer experience. Stop at NONE unless approval is recorded.
