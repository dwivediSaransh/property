# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0182

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Define lawful official lookups, case assignment, optional permissioned field visit, reviewer QA, publication, recheck and disputes; prohibit requesting seller legal document uploads.

**Latest acceptance:** Given onboarding case with no papers, SOP sends work to staff research. Given forbidden portal activity, SOP stops and escalates. Given field visit, staff confirms lawful access and physical-scope-only claim.

**Latest hard dependencies:** MHP-0181;MHP-0437

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Context capsule — MHP-0182

Project: Maharashtra-first property and land SaaS, Pune/PCMC pilot. Next.js web, React Native mobile, ASP.NET Core + Hot Chocolate GraphQL, EF Core, SQL Server/Azure SQL and Azure hosting.

Epic objective: Pune and PCMC controlled pilot operations — Run a limited lawful pilot with trained reviewers and explicit trial success metrics.

Single target: `docs/pilot/REVIEWER_SOP.md`. Required effect: SOP states intake, evidence request, QA, escalation and dispute handling. Invalid case: Reject onboarding reviewer without training record.

Dependencies: `MHP-0181`. Entry gate: G09.

Data integrity: never conflate a property record with listing/seller. Keep district/taluka/village/urban locality plus survey/Gat/CTS provenance. Sensitive documents are restricted by ownership, purpose and reviewer role. Any title or litigation assessment is a limited evidence-backed review, not a government-certified clean-title assertion.

Assumptions to verify in repository: exact file paths, service namespaces, EF Core migration state, GraphQL schema, test runner and currently approved integration rights. Treat this file as a design brief, not code inspection evidence.

## V3 interoperability capsule
Implement `docs/pilot/REVIEWER_SOP.md` as an isolated contract-driven slice. Never claim a government data source is complete or licensed; protect private listing/evidence fields. Include typed GraphQL/client parity test when story touches the customer experience. Stop at G09 unless approval is recorded.
