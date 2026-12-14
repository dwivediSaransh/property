# Test contract — MHP-0136

- `T-MHP-0136-POS` — authorized valid scenario: Fingerprint includes normalized parcel, media hash and seller signals.
- `T-MHP-0136-NEG` — invalid/edge scenario: Reject automatic merge based on partial fingerprint.
- `T-MHP-0136-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.

## V3 test evidence expansion
- `T-MHP-0136-POS` — happy: check `Define duplicate listing fingerprint` and record observed status + evidence.
- `T-MHP-0136-NEG` — invalid data: check `Define duplicate listing fingerprint` and record observed status + evidence.
- `T-MHP-0136-AUTH` — cross-user RBAC: check `Define duplicate listing fingerprint` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
