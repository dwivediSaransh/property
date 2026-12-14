# Executable test specification — MHP-0306

No test has been run. Use synthetic test fixtures with no government source scraping.

- `MHP-0306-POS` — happy: check `Assemble human-approved GA versus limited pilot launch certificate` and record observed status + evidence.
- `MHP-0306-NEG` — invalid data: check `Assemble human-approved GA versus limited pilot launch certificate` and record observed status + evidence.
- `MHP-0306-AUTH` — cross-user RBAC: check `Assemble human-approved GA versus limited pilot launch certificate` and record observed status + evidence.
- `MHP-0306-REPLAY` — replay/idempotency: check `Assemble human-approved GA versus limited pilot launch certificate` and record observed status + evidence.
- `MHP-0306-E2E` — integrated parity/latency: check `Assemble human-approved GA versus limited pilot launch certificate` and record observed status + evidence.

## Example arrange/act/assert trace
```text
Arrange: synthetic actor with permitted role, approved state, typed input.
Act: call GateEvidence(sourceRights,tests,security,legal,performance).
Assert: Decision; Pilot permitted only within approved scope; GA requires all agreed exit criteria and UAT artifacts. Implement only the declared file/contract plus its closest tests.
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
