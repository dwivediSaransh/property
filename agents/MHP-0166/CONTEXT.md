# Context capsule — MHP-0166

Project: Maharashtra-first property and land SaaS, Pune/PCMC pilot. Next.js web, React Native mobile, ASP.NET Core + Hot Chocolate GraphQL, EF Core, SQL Server/Azure SQL and Azure hosting.

Epic objective: React Native iOS and Android client — Mobile feature parity for core buyer discovery and visits.

Single target: `apps/mobile/src/navigation/AppNavigator.tsx`. Required effect: Navigation separates auth, buyer, seller and app settings stacks. Invalid case: Reject unauthorized deep link.

Dependencies: `MHP-0040`, `MHP-0070`, `MHP-0085`, `MHP-0150`. Entry gate: G08.

Data integrity: never conflate a property record with listing/seller. Keep district/taluka/village/urban locality plus survey/Gat/CTS provenance. Sensitive documents are restricted by ownership, purpose and reviewer role. Any title or litigation assessment is a limited evidence-backed review, not a government-certified clean-title assertion.

Assumptions to verify in repository: exact file paths, service namespaces, EF Core migration state, GraphQL schema, test runner and currently approved integration rights. Treat this file as a design brief, not code inspection evidence.

## V3 interoperability capsule
Implement `apps/mobile/src/navigation/AppNavigator.tsx` as an isolated contract-driven slice. Never claim a government data source is complete or licensed; protect private listing/evidence fields. Include typed GraphQL/client parity test when story touches the customer experience. Stop at G08 unless approval is recorded.
