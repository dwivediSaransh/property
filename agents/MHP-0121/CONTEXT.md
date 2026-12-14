# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0121

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Case: NotAssessed -> ResearchQueued -> RecordsInReview -> FieldVisitOptional -> ReviewerQA -> PublishedFindings -> Reopened. Field visit not required for all cases.

**Latest acceptance:** Given valid staff assignment and lawful source access, when case moves, then audit actor and evidence; field visit is optional. Given missing evidence, then Inconclusive, not Pass. Unauthorized transitions rejected.

**Latest hard dependencies:** MHP-0090;MHP-0095;MHP-0105;MHP-0110;MHP-0115;MHP-0120;MHP-0429;MHP-0430

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Context capsule — MHP-0121

Project: Maharashtra-first property and land SaaS, Pune/PCMC pilot. Next.js web, React Native mobile, ASP.NET Core + Hot Chocolate GraphQL, EF Core, SQL Server/Azure SQL and Azure hosting.

Epic objective: Verification case workflow and reviewer QA — Independent review and state tracking with disallowance of self-approval.

Single target: `services/api/Modules/Verification/VerificationCaseState.cs`. Required effect: Case transitions Intake, EvidencePending, UnderReview, QA, Closed and Reopened. Invalid case: Reject skipping QA on high-risk case.

Dependencies: `MHP-0090`, `MHP-0095`, `MHP-0105`, `MHP-0110`, `MHP-0115`, `MHP-0120`. Entry gate: G07.

Data integrity: never conflate a property record with listing/seller. Keep district/taluka/village/urban locality plus survey/Gat/CTS provenance. Sensitive documents are restricted by ownership, purpose and reviewer role. Any title or litigation assessment is a limited evidence-backed review, not a government-certified clean-title assertion.

Assumptions to verify in repository: exact file paths, service namespaces, EF Core migration state, GraphQL schema, test runner and currently approved integration rights. Treat this file as a design brief, not code inspection evidence.

## V3 interoperability capsule
Implement `services/api/Modules/Verification/VerificationCaseState.cs` as an isolated contract-driven slice. Never claim a government data source is complete or licensed; protect private listing/evidence fields. Include typed GraphQL/client parity test when story touches the customer experience. Stop at G07 unless approval is recorded.
