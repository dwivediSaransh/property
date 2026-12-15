# Test contract — MHP-0183

- `T-MHP-0183-POS` — authorized valid scenario: Demo shows flat, land and commercial categories with clearly synthetic values.
- `T-MHP-0183-NEG` — invalid/edge scenario: Reject live property marked synthetic without consent.
- `T-MHP-0183-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.

## V3 test evidence expansion
- `T-MHP-0183-POS` — happy: check `Generate synthetic demo listings` and record observed status + evidence.
- `T-MHP-0183-NEG` — invalid data: check `Generate synthetic demo listings` and record observed status + evidence.
- `T-MHP-0183-AUTH` — cross-user RBAC: check `Generate synthetic demo listings` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
