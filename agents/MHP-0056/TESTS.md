# Test contract — MHP-0056

- `T-MHP-0056-POS` — authorized valid scenario: Policy records API product, storage limits, quotas and terms checks.
- `T-MHP-0056-NEG` — invalid/edge scenario: Reject storing prohibited Places content indefinitely.
- `T-MHP-0056-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.


## V2 product regression — 2026-10-30
Confirm maps, geocoding, derived content retention and tiles display licensing; never ship unauthorized satellite/parcel map extraction.

- `REG-MHP-0056-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0056-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 test evidence expansion
- `T-MHP-0056-POS` — happy: check `Document map licensing and quota` and record observed status + evidence.
- `T-MHP-0056-NEG` — invalid data: check `Document map licensing and quota` and record observed status + evidence.
- `T-MHP-0056-AUTH` — cross-user RBAC: check `Document map licensing and quota` and record observed status + evidence.
- `REG-MHP-0056-EDGE` — replay/idempotency: check `Document map licensing and quota` and record observed status + evidence.
- `REG-MHP-0056-MOBILE` — integrated parity/latency: check `Document map licensing and quota` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
