# Executable test specification — MHP-0279

No test has been run. Use synthetic test fixtures with no government source scraping.

- `MHP-0279-POS` — happy: check `Implement robust comparables normalization and exclusions` and record observed status + evidence.
- `MHP-0279-NEG` — invalid data: check `Implement robust comparables normalization and exclusions` and record observed status + evidence.
- `MHP-0279-AUTH` — cross-user RBAC: check `Implement robust comparables normalization and exclusions` and record observed status + evidence.
- `MHP-0279-REPLAY` — replay/idempotency: check `Implement robust comparables normalization and exclusions` and record observed status + evidence.
- `MHP-0279-E2E` — integrated parity/latency: check `Implement robust comparables normalization and exclusions` and record observed status + evidence.

## Example arrange/act/assert trace
```text
Arrange: synthetic actor with permitted role, approved state, typed input.
Act: call Normalize(deed,unit,builtArea,landArea).
Assert: ComparableOrExclude; Separate land from flat, use correct area denominator and clearly label sample distance. Implement only the declared file/contract plus its closest tests.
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
