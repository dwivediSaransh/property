# Test contract — MHP-0097

- `T-MHP-0097-POS` — authorized valid scenario: Timeline orders registered and pending mutations with explicit states.
- `T-MHP-0097-NEG` — invalid/edge scenario: Reject pending mutation as finalized.
- `T-MHP-0097-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.

## V3 test evidence expansion
- `T-MHP-0097-POS` — happy: check `Add mutation chronology builder` and record observed status + evidence.
- `T-MHP-0097-NEG` — invalid data: check `Add mutation chronology builder` and record observed status + evidence.
- `T-MHP-0097-AUTH` — cross-user RBAC: check `Add mutation chronology builder` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
