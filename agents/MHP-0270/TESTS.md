# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0270

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Owner/agent/developer journeys save drafts and publish to moderation with declarations, consent and property facts only. Verification is back-office research.

**Latest acceptance:** Given each role without property papers, draft can save and reach moderation. Given absent staff checks, UI shows Not assessed. Unauthorized seller or revoked consent blocks contact.

**Latest hard dependencies:** MHP-0269;MHP-0252;MHP-0439

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Executable test specification — MHP-0270

No test has been run. Use synthetic test fixtures with no government source scraping.

- `MHP-0270-POS` — happy: check `Run seller web journey matrix across user roles` and record observed status + evidence.
- `MHP-0270-NEG` — invalid data: check `Run seller web journey matrix across user roles` and record observed status + evidence.
- `MHP-0270-AUTH` — cross-user RBAC: check `Run seller web journey matrix across user roles` and record observed status + evidence.
- `MHP-0270-REPLAY` — replay/idempotency: check `Run seller web journey matrix across user roles` and record observed status + evidence.
- `MHP-0270-E2E` — integrated parity/latency: check `Run seller web journey matrix across user roles` and record observed status + evidence.

## Example arrange/act/assert trace
```text
Arrange: synthetic actor with permitted role, approved state, typed input.
Act: call OwnerAgentDeveloper.
Assert: Draft->Upload->Submit->Review; Check role/type conditional fields, resume, rejected mandate and moderator-only approval. Implement only the declared file/contract plus its closest tests.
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
