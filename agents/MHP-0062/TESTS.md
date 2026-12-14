# Test contract — MHP-0062

- `T-MHP-0062-POS` — authorized valid scenario: Query returns only public Published listings with stable ordering.
- `T-MHP-0062-NEG` — invalid/edge scenario: Reject draft or suspended records in results.
- `T-MHP-0062-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.


## V2 product regression — 2026-10-30
Index published-only results with bounded result counts; test combined filters/sort across flats, commercial and agricultural/NA land.

- `REG-MHP-0062-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0062-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 test evidence expansion
- `T-MHP-0062-POS` — happy: check `Implement indexed search query` and record observed status + evidence.
- `T-MHP-0062-NEG` — invalid data: check `Implement indexed search query` and record observed status + evidence.
- `T-MHP-0062-AUTH` — cross-user RBAC: check `Implement indexed search query` and record observed status + evidence.
- `REG-MHP-0062-EDGE` — replay/idempotency: check `Implement indexed search query` and record observed status + evidence.
- `REG-MHP-0062-MOBILE` — integrated parity/latency: check `Implement indexed search query` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
