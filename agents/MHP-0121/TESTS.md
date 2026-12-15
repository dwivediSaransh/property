# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0121

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Case: NotAssessed -> ResearchQueued -> RecordsInReview -> FieldVisitOptional -> ReviewerQA -> PublishedFindings -> Reopened. Field visit not required for all cases.

**Latest acceptance:** Given valid staff assignment and lawful source access, when case moves, then audit actor and evidence; field visit is optional. Given missing evidence, then Inconclusive, not Pass. Unauthorized transitions rejected.

**Latest hard dependencies:** MHP-0090;MHP-0095;MHP-0105;MHP-0110;MHP-0115;MHP-0120;MHP-0429;MHP-0430

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Test contract — MHP-0121

- `T-MHP-0121-POS` — authorized valid scenario: Case transitions Intake, EvidencePending, UnderReview, QA, Closed and Reopened.
- `T-MHP-0121-NEG` — invalid/edge scenario: Reject skipping QA on high-risk case.
- `T-MHP-0121-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.


## V2 product regression — 2026-10-30
Evidence-review lifecycle separates unreviewed/matched/discrepant/unavailable; approvals require named reviewer.

- `REG-MHP-0121-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0121-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 test evidence expansion
- `T-MHP-0121-POS` — happy: check `Define verification case state machine` and record observed status + evidence.
- `T-MHP-0121-NEG` — invalid data: check `Define verification case state machine` and record observed status + evidence.
- `T-MHP-0121-AUTH` — cross-user RBAC: check `Define verification case state machine` and record observed status + evidence.
- `REG-MHP-0121-EDGE` — replay/idempotency: check `Define verification case state machine` and record observed status + evidence.
- `REG-MHP-0121-MOBILE` — integrated parity/latency: check `Define verification case state machine` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
