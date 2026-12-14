# Test contract — MHP-0111

- `T-MHP-0111-POS` — authorized valid scenario: Capture party aliases, courts, districts and search date.
- `T-MHP-0111-NEG` — invalid/edge scenario: Reject broad name-only search as exhaustive.
- `T-MHP-0111-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.


## V2 product regression — 2026-10-30
Court-search query must capture jurisdiction, identifier/name ambiguity, as-of date and accessible court systems.

- `REG-MHP-0111-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0111-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 test evidence expansion
- `T-MHP-0111-POS` — happy: check `Define case-search query record` and record observed status + evidence.
- `T-MHP-0111-NEG` — invalid data: check `Define case-search query record` and record observed status + evidence.
- `T-MHP-0111-AUTH` — cross-user RBAC: check `Define case-search query record` and record observed status + evidence.
- `REG-MHP-0111-EDGE` — replay/idempotency: check `Define case-search query record` and record observed status + evidence.
- `REG-MHP-0111-MOBILE` — integrated parity/latency: check `Define case-search query record` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
