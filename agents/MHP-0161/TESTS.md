# Test contract — MHP-0161

- `T-MHP-0161-POS` — authorized valid scenario: Events distinguish listing views, saves, leads and review SLA.
- `T-MHP-0161-NEG` — invalid/edge scenario: Reject event with document text or raw identity ID.
- `T-MHP-0161-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.


## V2 product regression — 2026-10-30
Events must not contain direct identifiers or private evidence; tags support search-to-contact and verification-view funnels.

- `REG-MHP-0161-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0161-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 test evidence expansion
- `T-MHP-0161-POS` — happy: check `Define privacy-safe event catalog` and record observed status + evidence.
- `T-MHP-0161-NEG` — invalid data: check `Define privacy-safe event catalog` and record observed status + evidence.
- `T-MHP-0161-AUTH` — cross-user RBAC: check `Define privacy-safe event catalog` and record observed status + evidence.
- `REG-MHP-0161-EDGE` — replay/idempotency: check `Define privacy-safe event catalog` and record observed status + evidence.
- `REG-MHP-0161-MOBILE` — integrated parity/latency: check `Define privacy-safe event catalog` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
