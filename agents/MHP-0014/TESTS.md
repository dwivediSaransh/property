# Test contract — MHP-0014

- `T-MHP-0014-POS` — authorized valid scenario: Local, staging and production secrets and storage are isolated.
- `T-MHP-0014-NEG` — invalid/edge scenario: Reject production credentials in checked-in config.
- `T-MHP-0014-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.

## V3 test evidence expansion
- `T-MHP-0014-POS` — happy: check `Define environment configuration boundaries` and record observed status + evidence.
- `T-MHP-0014-NEG` — invalid data: check `Define environment configuration boundaries` and record observed status + evidence.
- `T-MHP-0014-AUTH` — cross-user RBAC: check `Define environment configuration boundaries` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
