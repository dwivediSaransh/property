# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0034

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Seller role mutation accepts role, contact consent and authority declaration; server stores status Unverified pending independent staff check.

**Latest acceptance:** Given no documents, when role mutation is valid, then seller profile saves. Given conflicting or false role fields, when submitted, then reject or mark review. Given another account identifier, when mutation is attempted, then authorization denies.

**Latest hard dependencies:** MHP-0032;MHP-0033;MHP-0427

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Context capsule — MHP-0034

Project: Maharashtra-first property and land SaaS, Pune/PCMC pilot. Next.js web, React Native mobile, ASP.NET Core + Hot Chocolate GraphQL, EF Core, SQL Server/Azure SQL and Azure hosting.

Epic objective: Seller onboarding and authority evidence — Owner, co-owner, agent and promoter flows separated by representation and authority.

Single target: `services/api/Modules/Seller/SaveSellerProfileMutation.cs`. Required effect: Owner can save draft and submit capacity-specific profile. Invalid case: Reject changing another seller profile.

Dependencies: `MHP-0032`, `MHP-0033`. Entry gate: G03.

Data integrity: never conflate a property record with listing/seller. Keep district/taluka/village/urban locality plus survey/Gat/CTS provenance. Sensitive documents are restricted by ownership, purpose and reviewer role. Any title or litigation assessment is a limited evidence-backed review, not a government-certified clean-title assertion.

Assumptions to verify in repository: exact file paths, service namespaces, EF Core migration state, GraphQL schema, test runner and currently approved integration rights. Treat this file as a design brief, not code inspection evidence.

## V3 interoperability capsule
Implement `services/api/Modules/Seller/SaveSellerProfileMutation.cs` as an isolated contract-driven slice. Never claim a government data source is complete or licensed; protect private listing/evidence fields. Include typed GraphQL/client parity test when story touches the customer experience. Stop at G03 unless approval is recorded.
