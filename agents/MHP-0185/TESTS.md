# Test contract — MHP-0185

- `T-MHP-0185-POS` — authorized valid scenario: Bundle cites passed gates, tests, privacy review and operations staffing.
- `T-MHP-0185-NEG` — invalid/edge scenario: Reject Go if G10 approval or critical signoff missing.
- `T-MHP-0185-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.

## V3 test evidence expansion
- `T-MHP-0185-POS` — happy: check `Draft go/no-go evidence bundle` and record observed status + evidence.
- `T-MHP-0185-NEG` — invalid data: check `Draft go/no-go evidence bundle` and record observed status + evidence.
- `T-MHP-0185-AUTH` — cross-user RBAC: check `Draft go/no-go evidence bundle` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
