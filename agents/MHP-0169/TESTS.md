# Test contract — MHP-0169

- `T-MHP-0169-POS` — authorized valid scenario: Swipe includes button alternatives and action rollback.
- `T-MHP-0169-NEG` — invalid/edge scenario: Reject duplicate events on gesture replay.
- `T-MHP-0169-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.


## V2 product regression — 2026-10-30
Swipe alternatives must be accessible and equivalent to save/hide; no accidental private-doc share on card interaction.

- `REG-MHP-0169-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0169-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 test evidence expansion
- `T-MHP-0169-POS` — happy: check `Build native swipe interaction` and record observed status + evidence.
- `T-MHP-0169-NEG` — invalid data: check `Build native swipe interaction` and record observed status + evidence.
- `T-MHP-0169-AUTH` — cross-user RBAC: check `Build native swipe interaction` and record observed status + evidence.
- `REG-MHP-0169-EDGE` — replay/idempotency: check `Build native swipe interaction` and record observed status + evidence.
- `REG-MHP-0169-MOBILE` — integrated parity/latency: check `Build native swipe interaction` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
