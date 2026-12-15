# Test contract — MHP-0180

- `T-MHP-0180-POS` — authorized valid scenario: Report records scenario, outcome, evidence, defects and owner.
- `T-MHP-0180-NEG` — invalid/edge scenario: Reject release test approval with missing critical tests.
- `T-MHP-0180-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.


## V2 product regression — 2026-10-30
Go/no-go requires screenshots, accessibility, legal claims review, source-rights checklist, geospatial/privacy regression.

- `REG-MHP-0180-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0180-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 test evidence expansion
- `T-MHP-0180-POS` — happy: check `Create go/no-go test report template` and record observed status + evidence.
- `T-MHP-0180-NEG` — invalid data: check `Create go/no-go test report template` and record observed status + evidence.
- `T-MHP-0180-AUTH` — cross-user RBAC: check `Create go/no-go test report template` and record observed status + evidence.
- `REG-MHP-0180-EDGE` — replay/idempotency: check `Create go/no-go test report template` and record observed status + evidence.
- `REG-MHP-0180-MOBILE` — integrated parity/latency: check `Create go/no-go test report template` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
