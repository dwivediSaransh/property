# Context capsule — MHP-0146

Project: Maharashtra-first property and land SaaS, Pune/PCMC pilot. Next.js web, React Native mobile, ASP.NET Core + Hot Chocolate GraphQL, EF Core, SQL Server/Azure SQL and Azure hosting.

Epic objective: Localization, accessibility and UX consistency — English/Marathi support and usable UX for web and mobile.

Single target: `apps/web/src/i18n/en.json`. Required effect: Versioned semantic keys cover buyer, seller and verification labels. Invalid case: Reject inline hard-coded legal claims.

Dependencies: `MHP-0035`, `MHP-0040`. Entry gate: G05.

Data integrity: never conflate a property record with listing/seller. Keep district/taluka/village/urban locality plus survey/Gat/CTS provenance. Sensitive documents are restricted by ownership, purpose and reviewer role. Any title or litigation assessment is a limited evidence-backed review, not a government-certified clean-title assertion.

Assumptions to verify in repository: exact file paths, service namespaces, EF Core migration state, GraphQL schema, test runner and currently approved integration rights. Treat this file as a design brief, not code inspection evidence.

## V3 interoperability capsule
Implement `apps/web/src/i18n/en.json` as an isolated contract-driven slice. Never claim a government data source is complete or licensed; protect private listing/evidence fields. Include typed GraphQL/client parity test when story touches the customer experience. Stop at G05 unless approval is recorded.
