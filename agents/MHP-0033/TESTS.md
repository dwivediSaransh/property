# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0033

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** The checklist enumerates staff research checks by declared role: owner/co-owner/broker/authorized agent/promoter. Public onboarding never requests document upload; declarations are distinct from verified authority.

**Latest acceptance:** Given seller enters role and declaration only, when draft is saved, then no document is required. Given staff lacks authority evidence, when status is computed, then authority is Not Assessed/Unconfirmed; never Verified. Given an unauthorized actor, when accessing staff evidence, then deny and audit.

**Latest hard dependencies:** MHP-0031;MHP-0427

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Test contract — MHP-0033

- `T-MHP-0033-POS` — authorized valid scenario: Required evidence varies by owner, broker and developer capacity.
- `T-MHP-0033-NEG` — invalid/edge scenario: Reject incomplete claims as Verified.
- `T-MHP-0033-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.

## V3 test evidence expansion
- `T-MHP-0033-POS` — happy: check `Create authority evidence checklist` and record observed status + evidence.
- `T-MHP-0033-NEG` — invalid data: check `Create authority evidence checklist` and record observed status + evidence.
- `T-MHP-0033-AUTH` — cross-user RBAC: check `Create authority evidence checklist` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
