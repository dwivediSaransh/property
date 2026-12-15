# Test contract — MHP-0189

- `T-MHP-0189-POS` — authorized valid scenario: Rubric considers source coverage, reviewer capacity and geography quality.
- `T-MHP-0189-NEG` — invalid/edge scenario: Reject new district enabled solely by listing volume.
- `T-MHP-0189-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.

## V3 test evidence expansion
- `T-MHP-0189-POS` — happy: check `Define district rollout eligibility rubric` and record observed status + evidence.
- `T-MHP-0189-NEG` — invalid data: check `Define district rollout eligibility rubric` and record observed status + evidence.
- `T-MHP-0189-AUTH` — cross-user RBAC: check `Define district rollout eligibility rubric` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
