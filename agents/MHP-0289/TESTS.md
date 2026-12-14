# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0289

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Contact allowed for moderated, opted-in sellers even if platform research pending. Do not imply contact is proof of ownership.

**Latest acceptance:** Given research pending, contact allowed under seller consent; UI shows Not independently assessed. Given revoked consent or suspended listing, contact is blocked.

**Latest hard dependencies:** MHP-0077;MHP-0083;MHP-0239;MHP-0427

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Executable test specification — MHP-0289

No test has been run. Use synthetic test fixtures with no government source scraping.

- `MHP-0289-POS` — happy: check `Enforce contact eligibility and seller privacy at resolver` and record observed status + evidence.
- `MHP-0289-NEG` — invalid data: check `Enforce contact eligibility and seller privacy at resolver` and record observed status + evidence.
- `MHP-0289-AUTH` — cross-user RBAC: check `Enforce contact eligibility and seller privacy at resolver` and record observed status + evidence.
- `MHP-0289-REPLAY` — replay/idempotency: check `Enforce contact eligibility and seller privacy at resolver` and record observed status + evidence.
- `MHP-0289-E2E` — integrated parity/latency: check `Enforce contact eligibility and seller privacy at resolver` and record observed status + evidence.

## Example arrange/act/assert trace
```text
Arrange: synthetic actor with permitted role, approved state, typed input.
Act: call CanContact(viewerId,listingId,consent).
Assert: Decision; Buyer can request contact only for approved active listing with lawful purpose. Implement only the declared file/contract plus its closest tests.
Negative: malformed/duplicate/stale/unlicensed request -> typed error with no partial write.
Security: other owner's listing ID or missing role -> denied; no data leak.
Replay: repeat with same idempotency key -> no duplicate side effects, conflict on changed request.
```

## Discover actual runner (don't invent success)
- C# code: inspect solution and run `dotnet test <actual-test-csproj> --filter <matching-test>` when available.
- Web: inspect `package.json`; run relevant Playwright/RTL/Vitest command; do not assume dependencies installed.
- React Native: run configured Jest/Detox/Maestro and record Android/iOS device info.
- Infra/docs: validate config schema and obtain named human signoff.
- Save command, stdout summary, commit SHA, reviewer, date, evidence location and rollback state.
