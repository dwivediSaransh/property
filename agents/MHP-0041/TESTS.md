# Test contract — MHP-0041

- `T-MHP-0041-POS` — authorized valid scenario: Property persists independently of listing, seller and current offer.
- `T-MHP-0041-NEG` — invalid/edge scenario: Reject listing without a valid property reference.
- `T-MHP-0041-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.


## V2 product regression — 2026-10-30
Keep canonical Parcel, Property and Listing identities distinct: one survey parcel can have multiple listings without implying title proof.

- `REG-MHP-0041-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0041-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 test evidence expansion
- `T-MHP-0041-POS` — happy: check `Define Property and Listing entities` and record observed status + evidence.
- `T-MHP-0041-NEG` — invalid data: check `Define Property and Listing entities` and record observed status + evidence.
- `T-MHP-0041-AUTH` — cross-user RBAC: check `Define Property and Listing entities` and record observed status + evidence.
- `REG-MHP-0041-EDGE` — replay/idempotency: check `Define Property and Listing entities` and record observed status + evidence.
- `REG-MHP-0041-MOBILE` — integrated parity/latency: check `Define Property and Listing entities` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
