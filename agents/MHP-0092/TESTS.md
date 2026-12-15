# Test contract — MHP-0092

- `T-MHP-0092-POS` — authorized valid scenario: Model captures holder, district, taluka, village, survey or Gat and document date.
- `T-MHP-0092-NEG` — invalid/edge scenario: Reject document missing record jurisdiction.
- `T-MHP-0092-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.

## V3 test evidence expansion
- `T-MHP-0092-POS` — happy: check `Create RoR extraction field model` and record observed status + evidence.
- `T-MHP-0092-NEG` — invalid data: check `Create RoR extraction field model` and record observed status + evidence.
- `T-MHP-0092-AUTH` — cross-user RBAC: check `Create RoR extraction field model` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
