# Test contract — MHP-0057

- `T-MHP-0057-POS` — authorized valid scenario: Coordinates have explicit lat/lng ranges and optional accuracy.
- `T-MHP-0057-NEG` — invalid/edge scenario: Reject latitude beyond valid bounds.
- `T-MHP-0057-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.

## V3 test evidence expansion
- `T-MHP-0057-POS` — happy: check `Define geo coordinate value object` and record observed status + evidence.
- `T-MHP-0057-NEG` — invalid data: check `Define geo coordinate value object` and record observed status + evidence.
- `T-MHP-0057-AUTH` — cross-user RBAC: check `Define geo coordinate value object` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
