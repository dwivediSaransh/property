# Executable test specification — MHP-0249

No test has been run. Use synthetic test fixtures with no government source scraping.

- `MHP-0249-POS` — happy: check `Implement index consumer with delete tombstones` and record observed status + evidence.
- `MHP-0249-NEG` — invalid data: check `Implement index consumer with delete tombstones` and record observed status + evidence.
- `MHP-0249-AUTH` — cross-user RBAC: check `Implement index consumer with delete tombstones` and record observed status + evidence.
- `MHP-0249-REPLAY` — replay/idempotency: check `Implement index consumer with delete tombstones` and record observed status + evidence.
- `MHP-0249-E2E` — integrated parity/latency: check `Implement index consumer with delete tombstones` and record observed status + evidence.

## Example arrange/act/assert trace
```text
Arrange: synthetic actor with permitted role, approved state, typed input.
Act: call OnListingEvent(type,id,version).
Assert: SearchIndexVersion; Search index reflects most recent publish, edit or withdrawal, never stale version. Implement only the declared file/contract plus its closest tests.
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
