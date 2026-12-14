# Context capsule — MHP-0139

Project: Maharashtra-first property and land SaaS, Pune/PCMC pilot. Next.js web, React Native mobile, ASP.NET Core + Hot Chocolate GraphQL, EF Core, SQL Server/Azure SQL and Azure hosting.

Epic objective: Fraud detection and abuse prevention — Avoid false fraud clearance; send suspicious signals to human review.

Single target: `apps/web/src/features/admin/FraudSignals.tsx`. Required effect: Reviewer can dismiss or escalate with documented reason. Invalid case: Reject auto-ban without policy.

Dependencies: `MHP-0137`, `MHP-0138`. Entry gate: G08.

Data integrity: never conflate a property record with listing/seller. Keep district/taluka/village/urban locality plus survey/Gat/CTS provenance. Sensitive documents are restricted by ownership, purpose and reviewer role. Any title or litigation assessment is a limited evidence-backed review, not a government-certified clean-title assertion.

Assumptions to verify in repository: exact file paths, service namespaces, EF Core migration state, GraphQL schema, test runner and currently approved integration rights. Treat this file as a design brief, not code inspection evidence.

## V3 interoperability capsule
Implement `apps/web/src/features/admin/FraudSignals.tsx` as an isolated contract-driven slice. Never claim a government data source is complete or licensed; protect private listing/evidence fields. Include typed GraphQL/client parity test when story touches the customer experience. Stop at G08 unless approval is recorded.
