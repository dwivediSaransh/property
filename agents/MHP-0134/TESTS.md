# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0134

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Seller may report incorrect listing/verification details and request independent staff recheck using supported reference hints; supplemental material optional, not demanded.

**Latest acceptance:** Given dispute without attachments, a case is opened and routed to staff. Given unverifiable allegation, show pending review rather than change title conclusion. Unauthorized actor cannot edit other listings.

**Latest hard dependencies:** MHP-0132;MHP-0133

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Test contract — MHP-0134

- `T-MHP-0134-POS` — authorized valid scenario: Seller can appeal and supply supplemental evidence.
- `T-MHP-0134-NEG` — invalid/edge scenario: Reject duplicate open appeal.
- `T-MHP-0134-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.

## V3 test evidence expansion
- `T-MHP-0134-POS` — happy: check `Create appeal intake model` and record observed status + evidence.
- `T-MHP-0134-NEG` — invalid data: check `Create appeal intake model` and record observed status + evidence.
- `T-MHP-0134-AUTH` — cross-user RBAC: check `Create appeal intake model` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
