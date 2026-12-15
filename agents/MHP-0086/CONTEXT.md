# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0086

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Evidence asset source is staff-sourced official portal, approved licensed provider or on-site inspection, with access purpose, retrieval date, evidence hash and privacy retention.

**Latest acceptance:** Given staff with approved source purpose, when evidence is captured, then provenance, source URL, restrictions and hash are recorded. Given unknown rights, publication/export is blocked. Given public user, raw private evidence is denied.

**Latest hard dependencies:** MHP-0010;MHP-0020;MHP-0030;MHP-0175;MHP-0428

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Context capsule — MHP-0086

Project: Maharashtra-first property and land SaaS, Pune/PCMC pilot. Next.js web, React Native mobile, ASP.NET Core + Hot Chocolate GraphQL, EF Core, SQL Server/Azure SQL and Azure hosting.

Epic objective: Private document vault and evidence custody — Preserve sensitive title documents under scoped, auditable access.

Single target: `services/api/Modules/Evidence/EvidenceAsset.cs`. Required effect: Asset stores owner, case, doc type, checksum, version and provenance. Invalid case: Reject document without owner and purpose.

Dependencies: `MHP-0010`, `MHP-0020`, `MHP-0030`, `MHP-0175`. Entry gate: G04.

Data integrity: never conflate a property record with listing/seller. Keep district/taluka/village/urban locality plus survey/Gat/CTS provenance. Sensitive documents are restricted by ownership, purpose and reviewer role. Any title or litigation assessment is a limited evidence-backed review, not a government-certified clean-title assertion.

Assumptions to verify in repository: exact file paths, service namespaces, EF Core migration state, GraphQL schema, test runner and currently approved integration rights. Treat this file as a design brief, not code inspection evidence.

## V3 interoperability capsule
Implement `services/api/Modules/Evidence/EvidenceAsset.cs` as an isolated contract-driven slice. Never claim a government data source is complete or licensed; protect private listing/evidence fields. Include typed GraphQL/client parity test when story touches the customer experience. Stop at G04 unless approval is recorded.
