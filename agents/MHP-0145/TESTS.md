# Test contract — MHP-0145

- `T-MHP-0145-POS` — authorized valid scenario: Screen displays entitlement, expiry and payment status from API.
- `T-MHP-0145-NEG` — invalid/edge scenario: Reject optimistic Paid label before verified payment.
- `T-MHP-0145-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.

## V3 test evidence expansion
- `T-MHP-0145-POS` — happy: check `Build subscription status screen` and record observed status + evidence.
- `T-MHP-0145-NEG` — invalid data: check `Build subscription status screen` and record observed status + evidence.
- `T-MHP-0145-AUTH` — cross-user RBAC: check `Build subscription status screen` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
