# Test contract — MHP-0007

- `T-MHP-0007-POS` — authorized valid scenario: 7/12, 8A, property card, MahaRERA and IGR list coverage and lawful channels.
- `T-MHP-0007-NEG` — invalid/edge scenario: Reject any source without an access-rights field.
- `T-MHP-0007-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.


## V2 product regression — 2026-10-30
Inventory IGR Index-II/deed search, ASR guidance, RoR/Mahabhumi, court coverage, MahaRERA and monthly transaction feeds with lawful access/coverage per district.

- `REG-MHP-0007-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0007-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 test evidence expansion
- `T-MHP-0007-POS` — happy: check `Register official source inventory` and record observed status + evidence.
- `T-MHP-0007-NEG` — invalid data: check `Register official source inventory` and record observed status + evidence.
- `T-MHP-0007-AUTH` — cross-user RBAC: check `Register official source inventory` and record observed status + evidence.
- `REG-MHP-0007-EDGE` — replay/idempotency: check `Register official source inventory` and record observed status + evidence.
- `REG-MHP-0007-MOBILE` — integrated parity/latency: check `Register official source inventory` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
