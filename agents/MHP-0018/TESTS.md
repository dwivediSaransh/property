# Test contract — MHP-0018

- `T-MHP-0018-POS` — authorized valid scenario: IaC plan separates dev/staging/prod resource groups and identities.
- `T-MHP-0018-NEG` — invalid/edge scenario: Reject shared production storage in dev.
- `T-MHP-0018-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.

## V3 test evidence expansion
- `T-MHP-0018-POS` — happy: check `Define Azure environment templates` and record observed status + evidence.
- `T-MHP-0018-NEG` — invalid data: check `Define Azure environment templates` and record observed status + evidence.
- `T-MHP-0018-AUTH` — cross-user RBAC: check `Define Azure environment templates` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
