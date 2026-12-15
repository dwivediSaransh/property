# Test contract — MHP-0144

- `T-MHP-0144-POS` — authorized valid scenario: Limits are enforced server-side and fail closed when policy invalid.
- `T-MHP-0144-NEG` — invalid/edge scenario: Reject bypass by client-supplied plan.
- `T-MHP-0144-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.

## V3 test evidence expansion
- `T-MHP-0144-POS` — happy: check `Add entitlement policy check` and record observed status + evidence.
- `T-MHP-0144-NEG` — invalid data: check `Add entitlement policy check` and record observed status + evidence.
- `T-MHP-0144-AUTH` — cross-user RBAC: check `Add entitlement policy check` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
