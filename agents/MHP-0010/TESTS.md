# Test contract — MHP-0010

- `T-MHP-0010-POS` — authorized valid scenario: Unknown government API and scraping permissions stay Not Approved with owner.
- `T-MHP-0010-NEG` — invalid/edge scenario: Reject undocumented automated scraping assumptions.
- `T-MHP-0010-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.


## V2 product regression — 2026-10-30
Fail closed when government bulk feeds or paid transaction data rights are unconfirmed; never silently reclassify manual records as official API matches.

- `REG-MHP-0010-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0010-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 test evidence expansion
- `T-MHP-0010-POS` — happy: check `Record unresolved access decisions` and record observed status + evidence.
- `T-MHP-0010-NEG` — invalid data: check `Record unresolved access decisions` and record observed status + evidence.
- `T-MHP-0010-AUTH` — cross-user RBAC: check `Record unresolved access decisions` and record observed status + evidence.
- `REG-MHP-0010-EDGE` — replay/idempotency: check `Record unresolved access decisions` and record observed status + evidence.
- `REG-MHP-0010-MOBILE` — integrated parity/latency: check `Record unresolved access decisions` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
