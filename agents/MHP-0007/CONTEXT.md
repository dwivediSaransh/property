# Context capsule — MHP-0007

Project: Maharashtra-first property and land SaaS, Pune/PCMC pilot. Next.js web, React Native mobile, ASP.NET Core + Hot Chocolate GraphQL, EF Core, SQL Server/Azure SQL and Azure hosting.

Epic objective: Legal boundaries and official data rights — No platform-generated clean-title guarantee; official-record access only where authorized.

Single target: `docs/legal/OFFICIAL_SOURCE_REGISTER.csv`. Required effect: 7/12, 8A, property card, MahaRERA and IGR list coverage and lawful channels. Invalid case: Reject any source without an access-rights field.

Dependencies: `MHP-0006`. Entry gate: G00.

Data integrity: never conflate a property record with listing/seller. Keep district/taluka/village/urban locality plus survey/Gat/CTS provenance. Sensitive documents are restricted by ownership, purpose and reviewer role. Any title or litigation assessment is a limited evidence-backed review, not a government-certified clean-title assertion.

Assumptions to verify in repository: exact file paths, service namespaces, EF Core migration state, GraphQL schema, test runner and currently approved integration rights. Treat this file as a design brief, not code inspection evidence.

## V3 interoperability capsule
Implement `docs/legal/OFFICIAL_SOURCE_REGISTER.csv` as an isolated contract-driven slice. Never claim a government data source is complete or licensed; protect private listing/evidence fields. Include typed GraphQL/client parity test when story touches the customer experience. Stop at G00 unless approval is recorded.
