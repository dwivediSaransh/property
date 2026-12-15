# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0088

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Scan and quarantine official records acquired by authorized internal staff; never require seller to send title documents as part of listing.

**Latest acceptance:** Given authorized internal source and clean scan, reviewer may inspect. Given malware, rights unknown or missing owner, keep quarantined. Public receives no raw files.

**Latest hard dependencies:** MHP-0086;MHP-0428

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Test contract — MHP-0088

- `T-MHP-0088-POS` — authorized valid scenario: Uploaded documents remain quarantined pending scan and review.
- `T-MHP-0088-NEG` — invalid/edge scenario: Reject quarantined content download.
- `T-MHP-0088-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.

## V3 test evidence expansion
- `T-MHP-0088-POS` — happy: check `Add malware scan quarantine flow` and record observed status + evidence.
- `T-MHP-0088-NEG` — invalid data: check `Add malware scan quarantine flow` and record observed status + evidence.
- `T-MHP-0088-AUTH` — cross-user RBAC: check `Add malware scan quarantine flow` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
