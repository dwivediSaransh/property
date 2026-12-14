# Test contract — MHP-0044

- `T-MHP-0044-POS` — authorized valid scenario: Draft, Submitted, InReview, Published, Suspended and Archived transitions are defined.
- `T-MHP-0044-NEG` — invalid/edge scenario: Reject Published directly from Draft.
- `T-MHP-0044-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.


## V2 product regression — 2026-10-30
Draft > submitted > review > published > suspended/archived; missing mandatory trust information never auto-publishes.

- `REG-MHP-0044-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0044-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 test evidence expansion
- `T-MHP-0044-POS` — happy: check `Define listing state machine` and record observed status + evidence.
- `T-MHP-0044-NEG` — invalid data: check `Define listing state machine` and record observed status + evidence.
- `T-MHP-0044-AUTH` — cross-user RBAC: check `Define listing state machine` and record observed status + evidence.
- `REG-MHP-0044-EDGE` — replay/idempotency: check `Define listing state machine` and record observed status + evidence.
- `REG-MHP-0044-MOBILE` — integrated parity/latency: check `Define listing state machine` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
