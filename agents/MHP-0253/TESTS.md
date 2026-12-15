# Executable test specification — MHP-0253

No test has been run. Use synthetic test fixtures with no government source scraping.

- `MHP-0253-POS` — happy: check `Define canonical administrative geography reference IDs` and record observed status + evidence.
- `MHP-0253-NEG` — invalid data: check `Define canonical administrative geography reference IDs` and record observed status + evidence.
- `MHP-0253-AUTH` — cross-user RBAC: check `Define canonical administrative geography reference IDs` and record observed status + evidence.
- `MHP-0253-REPLAY` — replay/idempotency: check `Define canonical administrative geography reference IDs` and record observed status + evidence.
- `MHP-0253-E2E` — integrated parity/latency: check `Define canonical administrative geography reference IDs` and record observed status + evidence.

## Example arrange/act/assert trace
```text
Arrange: synthetic actor with permitted role, approved state, typed input.
Act: call AdminKey(state,district,taluka,village,locality).
Assert: ValidationResult; Support rural village/Gat and city/CTS without confusing the two. Implement only the declared file/contract plus its closest tests.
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
