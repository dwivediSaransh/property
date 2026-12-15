# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0123

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Coverage is based on attempted staff official-source checks, time and jurisdiction, not whether seller submitted attachments.

**Latest acceptance:** Given no user-provided documents, when staff records credible search attempts, then completeness is computed for searched source types only. Given source unavailable, then state Unavailable and reason. No missing-seller-upload blocker.

**Latest hard dependencies:** MHP-0121;MHP-0431

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Context capsule — MHP-0123

Project: Maharashtra-first property and land SaaS, Pune/PCMC pilot. Next.js web, React Native mobile, ASP.NET Core + Hot Chocolate GraphQL, EF Core, SQL Server/Azure SQL and Azure hosting.

Epic objective: Verification case workflow and reviewer QA — Independent review and state tracking with disallowance of self-approval.

Single target: `services/api/Modules/Verification/ChecklistCompletion.cs`. Required effect: Completion computes per-property required documents and unresolved gaps. Invalid case: Reject Completed if required evidence absent.

Dependencies: `MHP-0121`. Entry gate: G07.

Data integrity: never conflate a property record with listing/seller. Keep district/taluka/village/urban locality plus survey/Gat/CTS provenance. Sensitive documents are restricted by ownership, purpose and reviewer role. Any title or litigation assessment is a limited evidence-backed review, not a government-certified clean-title assertion.

Assumptions to verify in repository: exact file paths, service namespaces, EF Core migration state, GraphQL schema, test runner and currently approved integration rights. Treat this file as a design brief, not code inspection evidence.

## V3 interoperability capsule
Implement `services/api/Modules/Verification/ChecklistCompletion.cs` as an isolated contract-driven slice. Never claim a government data source is complete or licensed; protect private listing/evidence fields. Include typed GraphQL/client parity test when story touches the customer experience. Stop at G07 unless approval is recorded.
