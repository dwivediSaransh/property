# Test contract — MHP-0128

- `T-MHP-0128-POS` — authorized valid scenario: Immutable report snapshot is versioned and tenant-scoped.
- `T-MHP-0128-NEG` — invalid/edge scenario: Reject report before QA approval.
- `T-MHP-0128-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.

## V3 test evidence expansion
- `T-MHP-0128-POS` — happy: check `Add report generation service` and record observed status + evidence.
- `T-MHP-0128-NEG` — invalid data: check `Add report generation service` and record observed status + evidence.
- `T-MHP-0128-AUTH` — cross-user RBAC: check `Add report generation service` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
