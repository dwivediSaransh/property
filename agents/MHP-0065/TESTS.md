# Test contract — MHP-0065

- `T-MHP-0065-POS` — authorized valid scenario: Results sync filters and map/list URL state.
- `T-MHP-0065-NEG` — invalid/edge scenario: Reject stale response overwriting newer filter selection.
- `T-MHP-0065-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.


## V2 product regression — 2026-10-30
Web search bar supports 3 locality chips, list/map toggle, clear-all, deep-linkable filters, zero-results, sorting, loading and retry.

- `REG-MHP-0065-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0065-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 test evidence expansion
- `T-MHP-0065-POS` — happy: check `Build search and filter UI` and record observed status + evidence.
- `T-MHP-0065-NEG` — invalid data: check `Build search and filter UI` and record observed status + evidence.
- `T-MHP-0065-AUTH` — cross-user RBAC: check `Build search and filter UI` and record observed status + evidence.
- `REG-MHP-0065-EDGE` — replay/idempotency: check `Build search and filter UI` and record observed status + evidence.
- `REG-MHP-0065-MOBILE` — integrated parity/latency: check `Build search and filter UI` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
