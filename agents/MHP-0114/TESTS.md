# Test contract — MHP-0114

- `T-MHP-0114-POS` — authorized valid scenario: Case file records unsearched courts, inaccessible records and date limits.
- `T-MHP-0114-NEG` — invalid/edge scenario: Reject absence of cases as clearance.
- `T-MHP-0114-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.


## V2 product regression — 2026-10-30
Buyer text must say no matching case found within searched sources, rather than no litigation; unknown coverage shows unavailable.

- `REG-MHP-0114-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0114-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 test evidence expansion
- `T-MHP-0114-POS` — happy: check `Record litigation search limitations` and record observed status + evidence.
- `T-MHP-0114-NEG` — invalid data: check `Record litigation search limitations` and record observed status + evidence.
- `T-MHP-0114-AUTH` — cross-user RBAC: check `Record litigation search limitations` and record observed status + evidence.
- `REG-MHP-0114-EDGE` — replay/idempotency: check `Record litigation search limitations` and record observed status + evidence.
- `REG-MHP-0114-MOBILE` — integrated parity/latency: check `Record litigation search limitations` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
