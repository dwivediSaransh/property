# Test contract — MHP-0168

- `T-MHP-0168-POS` — authorized valid scenario: Screen provides property cards, filters and loading/error states.
- `T-MHP-0168-NEG` — invalid/edge scenario: Reject displaying suppressed listings from stale cache.
- `T-MHP-0168-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.


## V2 product regression — 2026-10-30
Mobile search reuses the web filter contract for map/list, 3 locations, category-specific fields, empty/error/offline states.

- `REG-MHP-0168-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0168-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 test evidence expansion
- `T-MHP-0168-POS` — happy: check `Create mobile buyer search screen` and record observed status + evidence.
- `T-MHP-0168-NEG` — invalid data: check `Create mobile buyer search screen` and record observed status + evidence.
- `T-MHP-0168-AUTH` — cross-user RBAC: check `Create mobile buyer search screen` and record observed status + evidence.
- `REG-MHP-0168-EDGE` — replay/idempotency: check `Create mobile buyer search screen` and record observed status + evidence.
- `REG-MHP-0168-MOBILE` — integrated parity/latency: check `Create mobile buyer search screen` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
