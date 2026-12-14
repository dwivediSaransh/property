# Test contract — MHP-0109

- `T-MHP-0109-POS` — authorized valid scenario: Assessment marks searches complete, partial or not available per scope.
- `T-MHP-0109-NEG` — invalid/edge scenario: Reject Partial as Complete.
- `T-MHP-0109-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.


## V2 product regression — 2026-10-30
Record search coverage: dates, SROs, aliases, unavailable systems and manual review; no result never equals no encumbrance.

- `REG-MHP-0109-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0109-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 test evidence expansion
- `T-MHP-0109-POS` — happy: check `Add search coverage assessment` and record observed status + evidence.
- `T-MHP-0109-NEG` — invalid data: check `Add search coverage assessment` and record observed status + evidence.
- `T-MHP-0109-AUTH` — cross-user RBAC: check `Add search coverage assessment` and record observed status + evidence.
- `REG-MHP-0109-EDGE` — replay/idempotency: check `Add search coverage assessment` and record observed status + evidence.
- `REG-MHP-0109-MOBILE` — integrated parity/latency: check `Add search coverage assessment` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
