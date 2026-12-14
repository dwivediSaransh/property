# Test contract — MHP-0061

- `T-MHP-0061-POS` — authorized valid scenario: Filter supports city, locality, price, type, area, status and verified-evidence indicator.
- `T-MHP-0061-NEG` — invalid/edge scenario: Reject invalid min/max filters.
- `T-MHP-0061-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.


## V2 product regression — 2026-10-30
Filter DTO includes category-specific area, price, district/taluka/village/locality, survey/CTS, amenities, seller capacity, trust level and data freshness.

- `REG-MHP-0061-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0061-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 test evidence expansion
- `T-MHP-0061-POS` — happy: check `Define listing filter DTO` and record observed status + evidence.
- `T-MHP-0061-NEG` — invalid data: check `Define listing filter DTO` and record observed status + evidence.
- `T-MHP-0061-AUTH` — cross-user RBAC: check `Define listing filter DTO` and record observed status + evidence.
- `REG-MHP-0061-EDGE` — replay/idempotency: check `Define listing filter DTO` and record observed status + evidence.
- `REG-MHP-0061-MOBILE` — integrated parity/latency: check `Define listing filter DTO` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
