# Test contract — MHP-0038

- `T-MHP-0038-POS` — authorized valid scenario: Buyer can save and resume own intent via GraphQL.
- `T-MHP-0038-NEG` — invalid/edge scenario: Reject changes to a different buyer account.
- `T-MHP-0038-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.

## V3 test evidence expansion
- `T-MHP-0038-POS` — happy: check `Add save-buyer-intent mutation` and record observed status + evidence.
- `T-MHP-0038-NEG` — invalid data: check `Add save-buyer-intent mutation` and record observed status + evidence.
- `T-MHP-0038-AUTH` — cross-user RBAC: check `Add save-buyer-intent mutation` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
