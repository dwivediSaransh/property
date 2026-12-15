# Test contract — MHP-0170

- `T-MHP-0170-POS` — authorized valid scenario: Screen displays time zone, rescheduling and cancellation state.
- `T-MHP-0170-NEG` — invalid/edge scenario: Reject local-device date mismatch changing meeting time.
- `T-MHP-0170-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.


## V2 product regression — 2026-10-30
Visits screen includes timezone handling and buyer/seller permissions, cancellation and no internet fallback.

- `REG-MHP-0170-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0170-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 test evidence expansion
- `T-MHP-0170-POS` — happy: check `Implement visit calendar mobile screen` and record observed status + evidence.
- `T-MHP-0170-NEG` — invalid data: check `Implement visit calendar mobile screen` and record observed status + evidence.
- `T-MHP-0170-AUTH` — cross-user RBAC: check `Implement visit calendar mobile screen` and record observed status + evidence.
- `REG-MHP-0170-EDGE` — replay/idempotency: check `Implement visit calendar mobile screen` and record observed status + evidence.
- `REG-MHP-0170-MOBILE` — integrated parity/latency: check `Implement visit calendar mobile screen` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
