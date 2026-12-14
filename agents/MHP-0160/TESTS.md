# Test contract — MHP-0160

- `T-MHP-0160-POS` — authorized valid scenario: Tests cover retention windows, holds and deletion request outcomes.
- `T-MHP-0160-NEG` — invalid/edge scenario: Reject deleting held evidence or retaining past authorized period.
- `T-MHP-0160-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.

## V3 test evidence expansion
- `T-MHP-0160-POS` — happy: check `Create retention deletion integration tests` and record observed status + evidence.
- `T-MHP-0160-NEG` — invalid data: check `Create retention deletion integration tests` and record observed status + evidence.
- `T-MHP-0160-AUTH` — cross-user RBAC: check `Create retention deletion integration tests` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
