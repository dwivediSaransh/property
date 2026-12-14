# Test contract — MHP-0021

- `T-MHP-0021-POS` — authorized valid scenario: Catalog covers flat, house, shop, office, warehouse, industrial, agricultural and NA land.
- `T-MHP-0021-NEG` — invalid/edge scenario: Reject unknown property category.
- `T-MHP-0021-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.


## V2 product regression — 2026-10-30
Separate apartment/villa/commercial/warehouse, agricultural land, NA converted plot, plotted development and mixed-use; use mutually exclusive flags where required.

- `REG-MHP-0021-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0021-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 test evidence expansion
- `T-MHP-0021-POS` — happy: check `Define property type enum and catalog` and record observed status + evidence.
- `T-MHP-0021-NEG` — invalid data: check `Define property type enum and catalog` and record observed status + evidence.
- `T-MHP-0021-AUTH` — cross-user RBAC: check `Define property type enum and catalog` and record observed status + evidence.
- `REG-MHP-0021-EDGE` — replay/idempotency: check `Define property type enum and catalog` and record observed status + evidence.
- `REG-MHP-0021-MOBILE` — integrated parity/latency: check `Define property type enum and catalog` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
