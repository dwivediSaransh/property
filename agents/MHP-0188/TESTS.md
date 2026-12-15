# Test contract — MHP-0188

- `T-MHP-0188-POS` — authorized valid scenario: Map identifies security, legal, operations and engineering on-call.
- `T-MHP-0188-NEG` — invalid/edge scenario: Reject unassigned severity-one incident.
- `T-MHP-0188-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.

## V3 test evidence expansion
- `T-MHP-0188-POS` — happy: check `Write incident response escalation map` and record observed status + evidence.
- `T-MHP-0188-NEG` — invalid data: check `Write incident response escalation map` and record observed status + evidence.
- `T-MHP-0188-AUTH` — cross-user RBAC: check `Write incident response escalation map` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
