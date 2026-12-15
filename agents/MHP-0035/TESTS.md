# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0035

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Show mobile OTP/account, role, contact consent, declaration, save/resume. Do not display legal document upload inputs.

**Latest acceptance:** Given no attachments, when seller completes required declaration, then onboarding proceeds. Given consent unchecked, when contact visibility is requested, then reject. Given staff-only evidence fields, then seller cannot read or mutate them.

**Latest hard dependencies:** MHP-0034;MHP-0427

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Test contract — MHP-0035

- `T-MHP-0035-POS` — authorized valid scenario: Form shows conditional fields and draft/resume state.
- `T-MHP-0035-NEG` — invalid/edge scenario: Reject submit with missing role-specific field.
- `T-MHP-0035-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.


## V2 product regression — 2026-10-30
Seller web onboarding steps must preserve draft on back navigation and show conditional agricultural/NA/flat fields with document upload progress.

- `REG-MHP-0035-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0035-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 test evidence expansion
- `T-MHP-0035-POS` — happy: check `Build seller role web form` and record observed status + evidence.
- `T-MHP-0035-NEG` — invalid data: check `Build seller role web form` and record observed status + evidence.
- `T-MHP-0035-AUTH` — cross-user RBAC: check `Build seller role web form` and record observed status + evidence.
- `REG-MHP-0035-EDGE` — replay/idempotency: check `Build seller role web form` and record observed status + evidence.
- `REG-MHP-0035-MOBILE` — integrated parity/latency: check `Build seller role web form` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
