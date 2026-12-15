# Test contract — MHP-0181

- `T-MHP-0181-POS` — authorized valid scenario: Matrix identifies city, property types, property-law applicability and out-of-scope data.
- `T-MHP-0181-NEG` — invalid/edge scenario: Reject scope outside approved Pune/PCMC geography.
- `T-MHP-0181-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.


## V2 product regression — 2026-10-30
Pilot includes agricultural/NA land, resale flat, commercial, parcel ambiguities and sparse/no monthly data cases.

- `REG-MHP-0181-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0181-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 test evidence expansion
- `T-MHP-0181-POS` — happy: check `Document pilot coverage matrix` and record observed status + evidence.
- `T-MHP-0181-NEG` — invalid data: check `Document pilot coverage matrix` and record observed status + evidence.
- `T-MHP-0181-AUTH` — cross-user RBAC: check `Document pilot coverage matrix` and record observed status + evidence.
- `REG-MHP-0181-EDGE` — replay/idempotency: check `Document pilot coverage matrix` and record observed status + evidence.
- `REG-MHP-0181-MOBILE` — integrated parity/latency: check `Document pilot coverage matrix` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
