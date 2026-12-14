# Test contract — MHP-0119

- `T-MHP-0119-POS` — authorized valid scenario: Rule flags inconsistent holders, area, parcel and dates across evidence.
- `T-MHP-0119-NEG` — invalid/edge scenario: Reject clean status when unresolved high-risk contradiction exists.
- `T-MHP-0119-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.


## V2 product regression — 2026-10-30
A mismatch across owner records blocks verified ownership summary pending reviewer resolution.

- `REG-MHP-0119-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0119-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 test evidence expansion
- `T-MHP-0119-POS` — happy: check `Add ownership contradiction rule` and record observed status + evidence.
- `T-MHP-0119-NEG` — invalid data: check `Add ownership contradiction rule` and record observed status + evidence.
- `T-MHP-0119-AUTH` — cross-user RBAC: check `Add ownership contradiction rule` and record observed status + evidence.
- `REG-MHP-0119-EDGE` — replay/idempotency: check `Add ownership contradiction rule` and record observed status + evidence.
- `REG-MHP-0119-MOBILE` — integrated parity/latency: check `Add ownership contradiction rule` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
