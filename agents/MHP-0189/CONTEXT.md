# Context capsule — MHP-0189

Project: Maharashtra-first property and land SaaS, Pune/PCMC pilot. Next.js web, React Native mobile, ASP.NET Core + Hot Chocolate GraphQL, EF Core, SQL Server/Azure SQL and Azure hosting.

Epic objective: Release readiness and statewide rollout — Release only with evidence; regional rollout is controlled and reversible.

Single target: `docs/release/DISTRICT_ROLLOUT_RULES.md`. Required effect: Rubric considers source coverage, reviewer capacity and geography quality. Invalid case: Reject new district enabled solely by listing volume.

Dependencies: `MHP-0187`, `MHP-0188`. Entry gate: G09.

Data integrity: never conflate a property record with listing/seller. Keep district/taluka/village/urban locality plus survey/Gat/CTS provenance. Sensitive documents are restricted by ownership, purpose and reviewer role. Any title or litigation assessment is a limited evidence-backed review, not a government-certified clean-title assertion.

Assumptions to verify in repository: exact file paths, service namespaces, EF Core migration state, GraphQL schema, test runner and currently approved integration rights. Treat this file as a design brief, not code inspection evidence.

## V3 interoperability capsule
Implement `docs/release/DISTRICT_ROLLOUT_RULES.md` as an isolated contract-driven slice. Never claim a government data source is complete or licensed; protect private listing/evidence fields. Include typed GraphQL/client parity test when story touches the customer experience. Stop at G09 unless approval is recorded.
