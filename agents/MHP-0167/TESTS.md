# Test contract — MHP-0167

- `T-MHP-0167-POS` — authorized valid scenario: Protected screens use token expiration and role checks.
- `T-MHP-0167-NEG` — invalid/edge scenario: Reject offline access to previously protected data after signout.
- `T-MHP-0167-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.


## V2 product regression — 2026-10-30
Mobile identity preserves anonymous search and authenticated contact; safe token handling and logout invalidation.

- `REG-MHP-0167-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0167-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 test evidence expansion
- `T-MHP-0167-POS` — happy: check `Implement mobile login boundary` and record observed status + evidence.
- `T-MHP-0167-NEG` — invalid data: check `Implement mobile login boundary` and record observed status + evidence.
- `T-MHP-0167-AUTH` — cross-user RBAC: check `Implement mobile login boundary` and record observed status + evidence.
- `REG-MHP-0167-EDGE` — replay/idempotency: check `Implement mobile login boundary` and record observed status + evidence.
- `REG-MHP-0167-MOBILE` — integrated parity/latency: check `Implement mobile login boundary` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
