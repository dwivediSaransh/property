# Test contract — MHP-0091

- `T-MHP-0091-POS` — authorized valid scenario: RoR 7/12, 8A, mutation extract and property card have distinct metadata.
- `T-MHP-0091-NEG` — invalid/edge scenario: Reject using a rural 7/12 as an urban property-card equivalent.
- `T-MHP-0091-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.


## V2 product regression — 2026-10-30
RoR types and source freshness: 7/12, 8A, urban property card, mutation; metadata is evidence, not title adjudication.

- `REG-MHP-0091-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0091-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 test evidence expansion
- `T-MHP-0091-POS` — happy: check `Define land record document types` and record observed status + evidence.
- `T-MHP-0091-NEG` — invalid data: check `Define land record document types` and record observed status + evidence.
- `T-MHP-0091-AUTH` — cross-user RBAC: check `Define land record document types` and record observed status + evidence.
- `REG-MHP-0091-EDGE` — replay/idempotency: check `Define land record document types` and record observed status + evidence.
- `REG-MHP-0091-MOBILE` — integrated parity/latency: check `Define land record document types` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
