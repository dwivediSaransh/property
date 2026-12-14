# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0182

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Define lawful official lookups, case assignment, optional permissioned field visit, reviewer QA, publication, recheck and disputes; prohibit requesting seller legal document uploads.

**Latest acceptance:** Given onboarding case with no papers, SOP sends work to staff research. Given forbidden portal activity, SOP stops and escalates. Given field visit, staff confirms lawful access and physical-scope-only claim.

**Latest hard dependencies:** MHP-0181;MHP-0437

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Test contract — MHP-0182

- `T-MHP-0182-POS` — authorized valid scenario: SOP states intake, evidence request, QA, escalation and dispute handling.
- `T-MHP-0182-NEG` — invalid/edge scenario: Reject onboarding reviewer without training record.
- `T-MHP-0182-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.

## V3 test evidence expansion
- `T-MHP-0182-POS` — happy: check `Write seller and reviewer SOP` and record observed status + evidence.
- `T-MHP-0182-NEG` — invalid data: check `Write seller and reviewer SOP` and record observed status + evidence.
- `T-MHP-0182-AUTH` — cross-user RBAC: check `Write seller and reviewer SOP` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
