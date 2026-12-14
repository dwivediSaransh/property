# Test contract — MHP-0022

- `T-MHP-0022-POS` — authorized valid scenario: District, taluka, village, city and locality relationships are explicit.
- `T-MHP-0022-NEG` — invalid/edge scenario: Reject village assigned to unrelated taluka.
- `T-MHP-0022-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.


## V2 product regression — 2026-10-30
Preserve district > taluka > village, city > ward > locality, PIN and SRO geographic provenance; aliases must not collapse distinct villages.

- `REG-MHP-0022-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0022-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 test evidence expansion
- `T-MHP-0022-POS` — happy: check `Model administrative geography` and record observed status + evidence.
- `T-MHP-0022-NEG` — invalid data: check `Model administrative geography` and record observed status + evidence.
- `T-MHP-0022-AUTH` — cross-user RBAC: check `Model administrative geography` and record observed status + evidence.
- `REG-MHP-0022-EDGE` — replay/idempotency: check `Model administrative geography` and record observed status + evidence.
- `REG-MHP-0022-MOBILE` — integrated parity/latency: check `Model administrative geography` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
