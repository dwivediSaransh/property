# Executable test specification — MHP-0291

No test has been run. Use synthetic test fixtures with no government source scraping.

- `MHP-0291-POS` — happy: check `Implement masked chat and bounded notification delivery` and record observed status + evidence.
- `MHP-0291-NEG` — invalid data: check `Implement masked chat and bounded notification delivery` and record observed status + evidence.
- `MHP-0291-AUTH` — cross-user RBAC: check `Implement masked chat and bounded notification delivery` and record observed status + evidence.
- `MHP-0291-REPLAY` — replay/idempotency: check `Implement masked chat and bounded notification delivery` and record observed status + evidence.
- `MHP-0291-E2E` — integrated parity/latency: check `Implement masked chat and bounded notification delivery` and record observed status + evidence.

## Example arrange/act/assert trace
```text
Arrange: synthetic actor with permitted role, approved state, typed input.
Act: call PostMessage(threadId,actorId,body).
Assert: MessageId; Only buyer and listing's authorized seller exchange sanitized messages. Implement only the declared file/contract plus its closest tests.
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
