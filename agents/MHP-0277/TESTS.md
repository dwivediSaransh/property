# Executable test specification — MHP-0277

No test has been run. Use synthetic test fixtures with no government source scraping.

- `MHP-0277-POS` — happy: check `Create transaction intake entitlement preflight` and record observed status + evidence.
- `MHP-0277-NEG` — invalid data: check `Create transaction intake entitlement preflight` and record observed status + evidence.
- `MHP-0277-AUTH` — cross-user RBAC: check `Create transaction intake entitlement preflight` and record observed status + evidence.
- `MHP-0277-REPLAY` — replay/idempotency: check `Create transaction intake entitlement preflight` and record observed status + evidence.
- `MHP-0277-E2E` — integrated parity/latency: check `Create transaction intake entitlement preflight` and record observed status + evidence.

## Example arrange/act/assert trace
```text
Arrange: synthetic actor with permitted role, approved state, typed input.
Act: call CanIngest(sourceId,licenceId,purpose,expiry).
Assert: Decision; Accept only approved and effective source/purpose and geography. Implement only the declared file/contract plus its closest tests.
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
