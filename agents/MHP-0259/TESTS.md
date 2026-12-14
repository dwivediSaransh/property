# Executable test specification — MHP-0259

No test has been run. Use synthetic test fixtures with no government source scraping.

- `MHP-0259-POS` — happy: check `Build server-rendered buyer search landing page` and record observed status + evidence.
- `MHP-0259-NEG` — invalid data: check `Build server-rendered buyer search landing page` and record observed status + evidence.
- `MHP-0259-AUTH` — cross-user RBAC: check `Build server-rendered buyer search landing page` and record observed status + evidence.
- `MHP-0259-REPLAY` — replay/idempotency: check `Build server-rendered buyer search landing page` and record observed status + evidence.
- `MHP-0259-E2E` — integrated parity/latency: check `Build server-rendered buyer search landing page` and record observed status + evidence.

## Example arrange/act/assert trace
```text
Arrange: synthetic actor with permitted role, approved state, typed input.
Act: call URL(searchParams).
Assert: SearchState; Show SEO-safe curated listings, search location and category without login. Implement only the declared file/contract plus its closest tests.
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
