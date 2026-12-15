# Test contract — MHP-0031

- `T-MHP-0031-POS` — authorized valid scenario: Capacity enumerates owner, co-owner, authorized agent, broker and promoter.
- `T-MHP-0031-NEG` — invalid/edge scenario: Reject unsupported capacity.
- `T-MHP-0031-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.


## V2 product regression — 2026-10-30
Distinguish legal owner, co-owner, POA, registered agent and builder; authority evidence requirements change by capacity.

- `REG-MHP-0031-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0031-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 test evidence expansion
- `T-MHP-0031-POS` — happy: check `Create seller capacity catalog` and record observed status + evidence.
- `T-MHP-0031-NEG` — invalid data: check `Create seller capacity catalog` and record observed status + evidence.
- `T-MHP-0031-AUTH` — cross-user RBAC: check `Create seller capacity catalog` and record observed status + evidence.
- `REG-MHP-0031-EDGE` — replay/idempotency: check `Create seller capacity catalog` and record observed status + evidence.
- `REG-MHP-0031-MOBILE` — integrated parity/latency: check `Create seller capacity catalog` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
