# Test contract — MHP-0024

- `T-MHP-0024-POS` — authorized valid scenario: Area helper converts square feet, square metres, acres and hectares with rounding rules.
- `T-MHP-0024-NEG` — invalid/edge scenario: Reject zero or negative area.
- `T-MHP-0024-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.


## V2 product regression — 2026-10-30
Normalize sq ft, sq m, acre, guntha, hectare to a canonical square metre; separate land area, built-up and carpet area.

- `REG-MHP-0024-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0024-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 test evidence expansion
- `T-MHP-0024-POS` — happy: check `Create measurement unit conversion helper` and record observed status + evidence.
- `T-MHP-0024-NEG` — invalid data: check `Create measurement unit conversion helper` and record observed status + evidence.
- `T-MHP-0024-AUTH` — cross-user RBAC: check `Create measurement unit conversion helper` and record observed status + evidence.
- `REG-MHP-0024-EDGE` — replay/idempotency: check `Create measurement unit conversion helper` and record observed status + evidence.
- `REG-MHP-0024-MOBILE` — integrated parity/latency: check `Create measurement unit conversion helper` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
