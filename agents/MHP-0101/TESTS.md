# Test contract — MHP-0101

- `T-MHP-0101-POS` — authorized valid scenario: Project records applicability, exception reasoning and reviewer identity.
- `T-MHP-0101-NEG` — invalid/edge scenario: Reject unknown status treated as Exempt.
- `T-MHP-0101-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.


## V2 product regression — 2026-10-30
RERA applicability is conditional, not universal for independent resale/agricultural parcels; unknown applicability shown as Not assessed.

- `REG-MHP-0101-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0101-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 test evidence expansion
- `T-MHP-0101-POS` — happy: check `Define RERA applicability decision` and record observed status + evidence.
- `T-MHP-0101-NEG` — invalid data: check `Define RERA applicability decision` and record observed status + evidence.
- `T-MHP-0101-AUTH` — cross-user RBAC: check `Define RERA applicability decision` and record observed status + evidence.
- `REG-MHP-0101-EDGE` — replay/idempotency: check `Define RERA applicability decision` and record observed status + evidence.
- `REG-MHP-0101-MOBILE` — integrated parity/latency: check `Define RERA applicability decision` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
