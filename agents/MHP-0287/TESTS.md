# Executable test specification — MHP-0287

No test has been run. Use synthetic test fixtures with no government source scraping.

- `MHP-0287-POS` — happy: check `Implement notification consent, secure tokens and safe logout` and record observed status + evidence.
- `MHP-0287-NEG` — invalid data: check `Implement notification consent, secure tokens and safe logout` and record observed status + evidence.
- `MHP-0287-AUTH` — cross-user RBAC: check `Implement notification consent, secure tokens and safe logout` and record observed status + evidence.
- `MHP-0287-REPLAY` — replay/idempotency: check `Implement notification consent, secure tokens and safe logout` and record observed status + evidence.
- `MHP-0287-E2E` — integrated parity/latency: check `Implement notification consent, secure tokens and safe logout` and record observed status + evidence.

## Example arrange/act/assert trace
```text
Arrange: synthetic actor with permitted role, approved state, typed input.
Act: call Register(device,actor,optIn).
Assert: DeviceRegistration; Opt-in visits/inquiries deliver notifications with minimal data. Implement only the declared file/contract plus its closest tests.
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
