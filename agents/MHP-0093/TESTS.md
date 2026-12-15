# Test contract — MHP-0093

- `T-MHP-0093-POS` — authorized valid scenario: Reviewer enters cited fields linked to uploaded original and page reference.
- `T-MHP-0093-NEG` — invalid/edge scenario: Reject silent overwriting of recorded value.
- `T-MHP-0093-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.

## V3 test evidence expansion
- `T-MHP-0093-POS` — happy: check `Implement reviewer manual RoR entry` and record observed status + evidence.
- `T-MHP-0093-NEG` — invalid data: check `Implement reviewer manual RoR entry` and record observed status + evidence.
- `T-MHP-0093-AUTH` — cross-user RBAC: check `Implement reviewer manual RoR entry` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
