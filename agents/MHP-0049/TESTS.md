# Test contract — MHP-0049

- `T-MHP-0049-POS` — authorized valid scenario: Shop, office and warehouse policy captures area, access, utility and permitted use.
- `T-MHP-0049-NEG` — invalid/edge scenario: Reject missing mandatory occupancy declaration.
- `T-MHP-0049-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.

## V3 test evidence expansion
- `T-MHP-0049-POS` — happy: check `Define commercial and warehouse policy` and record observed status + evidence.
- `T-MHP-0049-NEG` — invalid data: check `Define commercial and warehouse policy` and record observed status + evidence.
- `T-MHP-0049-AUTH` — cross-user RBAC: check `Define commercial and warehouse policy` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
