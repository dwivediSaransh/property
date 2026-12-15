# Test contract — MHP-0158

- `T-MHP-0158-POS` — authorized valid scenario: Consent revocation stops nonessential processing and records timestamp.
- `T-MHP-0158-NEG` — invalid/edge scenario: Reject revocation without audit trail.
- `T-MHP-0158-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.

## V3 test evidence expansion
- `T-MHP-0158-POS` — happy: check `Add consent revocation workflow` and record observed status + evidence.
- `T-MHP-0158-NEG` — invalid data: check `Add consent revocation workflow` and record observed status + evidence.
- `T-MHP-0158-AUTH` — cross-user RBAC: check `Add consent revocation workflow` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
