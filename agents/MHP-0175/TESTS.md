# Test contract — MHP-0175

- `T-MHP-0175-POS` — authorized valid scenario: CI detects breaking schema and generated client type drift.
- `T-MHP-0175-NEG` — invalid/edge scenario: Reject unreviewed breaking GraphQL field deletion.
- `T-MHP-0175-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.


## V2 product regression — 2026-10-30
Schema drift check must fail if web and native generated clients disagree on enum/units/verification statuses.

- `REG-MHP-0175-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0175-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 test evidence expansion
- `T-MHP-0175-POS` — happy: check `Generate client contract validation workflow` and record observed status + evidence.
- `T-MHP-0175-NEG` — invalid data: check `Generate client contract validation workflow` and record observed status + evidence.
- `T-MHP-0175-AUTH` — cross-user RBAC: check `Generate client contract validation workflow` and record observed status + evidence.
- `REG-MHP-0175-EDGE` — replay/idempotency: check `Generate client contract validation workflow` and record observed status + evidence.
- `REG-MHP-0175-MOBILE` — integrated parity/latency: check `Generate client contract validation workflow` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
