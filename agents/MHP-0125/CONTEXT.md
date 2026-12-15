# Context capsule — MHP-0125

Project: Maharashtra-first property and land SaaS, Pune/PCMC pilot. Next.js web, React Native mobile, ASP.NET Core + Hot Chocolate GraphQL, EF Core, SQL Server/Azure SQL and Azure hosting.

Epic objective: Verification case workflow and reviewer QA — Independent review and state tracking with disallowance of self-approval.

Single target: `apps/web/src/features/verification/CaseQueue.tsx`. Required effect: Queue filters by assignment, SLA, evidence state and blockers. Invalid case: Reject unauthorized reviewer case access.

Dependencies: `MHP-0124`. Entry gate: G07.

Data integrity: never conflate a property record with listing/seller. Keep district/taluka/village/urban locality plus survey/Gat/CTS provenance. Sensitive documents are restricted by ownership, purpose and reviewer role. Any title or litigation assessment is a limited evidence-backed review, not a government-certified clean-title assertion.

Assumptions to verify in repository: exact file paths, service namespaces, EF Core migration state, GraphQL schema, test runner and currently approved integration rights. Treat this file as a design brief, not code inspection evidence.

## V3 interoperability capsule
Implement `apps/web/src/features/verification/CaseQueue.tsx` as an isolated contract-driven slice. Never claim a government data source is complete or licensed; protect private listing/evidence fields. Include typed GraphQL/client parity test when story touches the customer experience. Stop at G07 unless approval is recorded.
