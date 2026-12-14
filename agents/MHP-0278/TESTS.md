# Executable test specification — MHP-0278

No test has been run. Use synthetic test fixtures with no government source scraping.

- `MHP-0278-POS` — happy: check `Build deterministic deed CSV mapper and quarantine` and record observed status + evidence.
- `MHP-0278-NEG` — invalid data: check `Build deterministic deed CSV mapper and quarantine` and record observed status + evidence.
- `MHP-0278-AUTH` — cross-user RBAC: check `Build deterministic deed CSV mapper and quarantine` and record observed status + evidence.
- `MHP-0278-REPLAY` — replay/idempotency: check `Build deterministic deed CSV mapper and quarantine` and record observed status + evidence.
- `MHP-0278-E2E` — integrated parity/latency: check `Build deterministic deed CSV mapper and quarantine` and record observed status + evidence.

## Example arrange/act/assert trace
```text
Arrange: synthetic actor with permitted role, approved state, typed input.
Act: call Map(csvRow,schemaVersion).
Assert: AcceptedOrQuarantine; Map instrument, executed/registered dates, consideration, area, unit and locality provenance. Implement only the declared file/contract plus its closest tests.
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
