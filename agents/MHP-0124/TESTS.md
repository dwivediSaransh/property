# Test contract — MHP-0124

- `T-MHP-0124-POS` — authorized valid scenario: Independent QA records rationale, reviewer and immutable decision timestamp.
- `T-MHP-0124-NEG` — invalid/edge scenario: Reject self-approval and decision without rationale.
- `T-MHP-0124-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.

## V3 test evidence expansion
- `T-MHP-0124-POS` — happy: check `Implement second-review QA decision` and record observed status + evidence.
- `T-MHP-0124-NEG` — invalid data: check `Implement second-review QA decision` and record observed status + evidence.
- `T-MHP-0124-AUTH` — cross-user RBAC: check `Implement second-review QA decision` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
