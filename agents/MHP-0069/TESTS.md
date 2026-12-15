# Test contract — MHP-0069

- `T-MHP-0069-POS` — authorized valid scenario: User can retrieve own saved published listings with pagination.
- `T-MHP-0069-NEG` — invalid/edge scenario: Reject access to another account's saves.
- `T-MHP-0069-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.


## V2 product regression — 2026-10-30
Saved search includes query version/filter hash and alert opt-in; alerts must not expose unpublished property.

- `REG-MHP-0069-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0069-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 test evidence expansion
- `T-MHP-0069-POS` — happy: check `Add saved listings query` and record observed status + evidence.
- `T-MHP-0069-NEG` — invalid data: check `Add saved listings query` and record observed status + evidence.
- `T-MHP-0069-AUTH` — cross-user RBAC: check `Add saved listings query` and record observed status + evidence.
- `REG-MHP-0069-EDGE` — replay/idempotency: check `Add saved listings query` and record observed status + evidence.
- `REG-MHP-0069-MOBILE` — integrated parity/latency: check `Add saved listings query` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
