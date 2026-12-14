# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0086

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Evidence asset source is staff-sourced official portal, approved licensed provider or on-site inspection, with access purpose, retrieval date, evidence hash and privacy retention.

**Latest acceptance:** Given staff with approved source purpose, when evidence is captured, then provenance, source URL, restrictions and hash are recorded. Given unknown rights, publication/export is blocked. Given public user, raw private evidence is denied.

**Latest hard dependencies:** MHP-0010;MHP-0020;MHP-0030;MHP-0175;MHP-0428

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Test contract — MHP-0086

- `T-MHP-0086-POS` — authorized valid scenario: Asset stores owner, case, doc type, checksum, version and provenance.
- `T-MHP-0086-NEG` — invalid/edge scenario: Reject document without owner and purpose.
- `T-MHP-0086-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.

## V3 test evidence expansion
- `T-MHP-0086-POS` — happy: check `Define evidence asset metadata` and record observed status + evidence.
- `T-MHP-0086-NEG` — invalid data: check `Define evidence asset metadata` and record observed status + evidence.
- `T-MHP-0086-AUTH` — cross-user RBAC: check `Define evidence asset metadata` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
