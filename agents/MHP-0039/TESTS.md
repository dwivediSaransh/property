# Test contract — MHP-0039

- `T-MHP-0039-POS` — authorized valid scenario: Wizard captures what, where and budget in progressive steps.
- `T-MHP-0039-NEG` — invalid/edge scenario: Reject completing wizard without mandatory values.
- `T-MHP-0039-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.


## V2 product regression — 2026-10-30
Buyer wizard allows guest search; optional login for saved search; restores partial progress on mobile/web and supports Marathi labels.

- `REG-MHP-0039-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0039-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 test evidence expansion
- `T-MHP-0039-POS` — happy: check `Create buyer intent wizard web UI` and record observed status + evidence.
- `T-MHP-0039-NEG` — invalid data: check `Create buyer intent wizard web UI` and record observed status + evidence.
- `T-MHP-0039-AUTH` — cross-user RBAC: check `Create buyer intent wizard web UI` and record observed status + evidence.
- `REG-MHP-0039-EDGE` — replay/idempotency: check `Create buyer intent wizard web UI` and record observed status + evidence.
- `REG-MHP-0039-MOBILE` — integrated parity/latency: check `Create buyer intent wizard web UI` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
