# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0123

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Coverage is based on attempted staff official-source checks, time and jurisdiction, not whether seller submitted attachments.

**Latest acceptance:** Given no user-provided documents, when staff records credible search attempts, then completeness is computed for searched source types only. Given source unavailable, then state Unavailable and reason. No missing-seller-upload blocker.

**Latest hard dependencies:** MHP-0121;MHP-0431

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Test contract — MHP-0123

- `T-MHP-0123-POS` — authorized valid scenario: Completion computes per-property required documents and unresolved gaps.
- `T-MHP-0123-NEG` — invalid/edge scenario: Reject Completed if required evidence absent.
- `T-MHP-0123-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.

## V3 test evidence expansion
- `T-MHP-0123-POS` — happy: check `Add evidence checklist completion service` and record observed status + evidence.
- `T-MHP-0123-NEG` — invalid data: check `Add evidence checklist completion service` and record observed status + evidence.
- `T-MHP-0123-AUTH` — cross-user RBAC: check `Add evidence checklist completion service` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
