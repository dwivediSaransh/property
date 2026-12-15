# Test contract — MHP-0178

- `T-MHP-0178-POS` — authorized valid scenario: Tests assert protected queries and mutations reject unauthorized actors.
- `T-MHP-0178-NEG` — invalid/edge scenario: Reject cross-owner read access.
- `T-MHP-0178-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.


## V2 product regression — 2026-10-30
Regression covers role leakage, hidden documents, seller authority expiry, duplicate lead and mass assignment.

- `REG-MHP-0178-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0178-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 test evidence expansion
- `T-MHP-0178-POS` — happy: check `Add GraphQL authorization regression suite` and record observed status + evidence.
- `T-MHP-0178-NEG` — invalid data: check `Add GraphQL authorization regression suite` and record observed status + evidence.
- `T-MHP-0178-AUTH` — cross-user RBAC: check `Add GraphQL authorization regression suite` and record observed status + evidence.
- `REG-MHP-0178-EDGE` — replay/idempotency: check `Add GraphQL authorization regression suite` and record observed status + evidence.
- `REG-MHP-0178-MOBILE` — integrated parity/latency: check `Add GraphQL authorization regression suite` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
