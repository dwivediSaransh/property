# Executable test specification — MHP-0245

No test has been run. Use synthetic test fixtures with no government source scraping.

- `MHP-0245-POS` — happy: check `Build reliable outbox relay for listing and lead events` and record observed status + evidence.
- `MHP-0245-NEG` — invalid data: check `Build reliable outbox relay for listing and lead events` and record observed status + evidence.
- `MHP-0245-AUTH` — cross-user RBAC: check `Build reliable outbox relay for listing and lead events` and record observed status + evidence.
- `MHP-0245-REPLAY` — replay/idempotency: check `Build reliable outbox relay for listing and lead events` and record observed status + evidence.
- `MHP-0245-E2E` — integrated parity/latency: check `Build reliable outbox relay for listing and lead events` and record observed status + evidence.

## Example arrange/act/assert trace
```text
Arrange: synthetic actor with permitted role, approved state, typed input.
Act: call OutboxMessage(id,aggregateId,type,payload,attemptCount).
Assert: DeliveredOrRetry; Persist domain mutation and outbox atomically, process at least once with idempotent consumers. Implement only the declared file/contract plus its closest tests.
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
