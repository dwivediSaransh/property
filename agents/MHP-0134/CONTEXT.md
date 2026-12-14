# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0134

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Seller may report incorrect listing/verification details and request independent staff recheck using supported reference hints; supplemental material optional, not demanded.

**Latest acceptance:** Given dispute without attachments, a case is opened and routed to staff. Given unverifiable allegation, show pending review rather than change title conclusion. Unauthorized actor cannot edit other listings.

**Latest hard dependencies:** MHP-0132;MHP-0133

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Context capsule — MHP-0134

Project: Maharashtra-first property and land SaaS, Pune/PCMC pilot. Next.js web, React Native mobile, ASP.NET Core + Hot Chocolate GraphQL, EF Core, SQL Server/Azure SQL and Azure hosting.

Epic objective: Administration and listing moderation — Moderation actions retain evidence and dual-control for sensitive changes.

Single target: `services/api/Modules/Admin/ModerationAppeal.cs`. Required effect: Seller can appeal and supply supplemental evidence. Invalid case: Reject duplicate open appeal.

Dependencies: `MHP-0132`, `MHP-0133`. Entry gate: G08.

Data integrity: never conflate a property record with listing/seller. Keep district/taluka/village/urban locality plus survey/Gat/CTS provenance. Sensitive documents are restricted by ownership, purpose and reviewer role. Any title or litigation assessment is a limited evidence-backed review, not a government-certified clean-title assertion.

Assumptions to verify in repository: exact file paths, service namespaces, EF Core migration state, GraphQL schema, test runner and currently approved integration rights. Treat this file as a design brief, not code inspection evidence.

## V3 interoperability capsule
Implement `services/api/Modules/Admin/ModerationAppeal.cs` as an isolated contract-driven slice. Never claim a government data source is complete or licensed; protect private listing/evidence fields. Include typed GraphQL/client parity test when story touches the customer experience. Stop at G08 unless approval is recorded.
