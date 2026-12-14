# Test contract — MHP-0048

- `T-MHP-0048-POS` — authorized valid scenario: Land policy captures survey or Gat, zoning, approach road and usage declaration.
- `T-MHP-0048-NEG` — invalid/edge scenario: Reject ambiguous unit without district context.
- `T-MHP-0048-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.


## V2 product regression — 2026-10-30
Agricultural / NA land forms require tenure, sale eligibility, access road, zoning/use, boundaries, area and conversion evidence as appropriate.

- `REG-MHP-0048-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0048-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 test evidence expansion
- `T-MHP-0048-POS` — happy: check `Define agricultural and NA plot policy` and record observed status + evidence.
- `T-MHP-0048-NEG` — invalid data: check `Define agricultural and NA plot policy` and record observed status + evidence.
- `T-MHP-0048-AUTH` — cross-user RBAC: check `Define agricultural and NA plot policy` and record observed status + evidence.
- `REG-MHP-0048-EDGE` — replay/idempotency: check `Define agricultural and NA plot policy` and record observed status + evidence.
- `REG-MHP-0048-MOBILE` — integrated parity/latency: check `Define agricultural and NA plot policy` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
