# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0095

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Review UI compares declared location/area/role against official RoR facts gathered by trained researchers; unresolved name/area mismatches remain flagged.

**Latest acceptance:** Given record matched to parcel, when reviewed, then show source, date, basis and differences. Given unknown or contradictory record, then no positive title status. Seller is never prompted to provide 7/12.

**Latest hard dependencies:** MHP-0094

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Context capsule — MHP-0095

Project: Maharashtra-first property and land SaaS, Pune/PCMC pilot. Next.js web, React Native mobile, ASP.NET Core + Hot Chocolate GraphQL, EF Core, SQL Server/Azure SQL and Azure hosting.

Epic objective: Maharashtra land RoR and urban property records — 7/12, 8A and urban property-card review with source provenance.

Single target: `apps/web/src/features/verification/RoRComparison.tsx`. Required effect: Screen displays seller claim versus source-backed field and discrepancy. Invalid case: Reject auto-marking a match as conclusive ownership.

Dependencies: `MHP-0094`. Entry gate: G04.

Data integrity: never conflate a property record with listing/seller. Keep district/taluka/village/urban locality plus survey/Gat/CTS provenance. Sensitive documents are restricted by ownership, purpose and reviewer role. Any title or litigation assessment is a limited evidence-backed review, not a government-certified clean-title assertion.

Assumptions to verify in repository: exact file paths, service namespaces, EF Core migration state, GraphQL schema, test runner and currently approved integration rights. Treat this file as a design brief, not code inspection evidence.

## V3 interoperability capsule
Implement `apps/web/src/features/verification/RoRComparison.tsx` as an isolated contract-driven slice. Never claim a government data source is complete or licensed; protect private listing/evidence fields. Include typed GraphQL/client parity test when story touches the customer experience. Stop at G04 unless approval is recorded.
