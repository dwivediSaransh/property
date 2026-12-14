# Test contract — MHP-0106

- `T-MHP-0106-POS` — authorized valid scenario: Scope contains SRO, district, period, identifier and coverage note.
- `T-MHP-0106-NEG` — invalid/edge scenario: Reject search with no period or jurisdiction.
- `T-MHP-0106-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.


## V2 product regression — 2026-10-30
Deed/index searches store query jurisdiction, period, type, source, coverage and index/registration identifiers.

- `REG-MHP-0106-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0106-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 test evidence expansion
- `T-MHP-0106-POS` — happy: check `Define registration search scope` and record observed status + evidence.
- `T-MHP-0106-NEG` — invalid data: check `Define registration search scope` and record observed status + evidence.
- `T-MHP-0106-AUTH` — cross-user RBAC: check `Define registration search scope` and record observed status + evidence.
- `REG-MHP-0106-EDGE` — replay/idempotency: check `Define registration search scope` and record observed status + evidence.
- `REG-MHP-0106-MOBILE` — integrated parity/latency: check `Define registration search scope` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
