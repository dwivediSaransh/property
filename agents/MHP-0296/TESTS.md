# Executable test specification — MHP-0296

No test has been run. Use synthetic test fixtures with no government source scraping.

- `MHP-0296-POS` — happy: check `Generate incremental XML sitemap with removal on withdraw` and record observed status + evidence.
- `MHP-0296-NEG` — invalid data: check `Generate incremental XML sitemap with removal on withdraw` and record observed status + evidence.
- `MHP-0296-AUTH` — cross-user RBAC: check `Generate incremental XML sitemap with removal on withdraw` and record observed status + evidence.
- `MHP-0296-REPLAY` — replay/idempotency: check `Generate incremental XML sitemap with removal on withdraw` and record observed status + evidence.
- `MHP-0296-E2E` — integrated parity/latency: check `Generate incremental XML sitemap with removal on withdraw` and record observed status + evidence.

## Example arrange/act/assert trace
```text
Arrange: synthetic actor with permitted role, approved state, typed input.
Act: call Sitemap(publicListings).
Assert: Urls; Only approved active public listings enter sitemap and withdrawn routes expire. Implement only the declared file/contract plus its closest tests.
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
