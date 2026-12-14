# Test contract — MHP-0046

- `T-MHP-0046-POS` — authorized valid scenario: Form definition tracks property type, version and active state.
- `T-MHP-0046-NEG` — invalid/edge scenario: Reject changing a published version in place.
- `T-MHP-0046-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.


## V2 product regression — 2026-10-30
Form schema must be versioned by category and channel, so web/mobile share required fields and backend validations.

- `REG-MHP-0046-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0046-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 test evidence expansion
- `T-MHP-0046-POS` — happy: check `Create versioned form definition schema` and record observed status + evidence.
- `T-MHP-0046-NEG` — invalid data: check `Create versioned form definition schema` and record observed status + evidence.
- `T-MHP-0046-AUTH` — cross-user RBAC: check `Create versioned form definition schema` and record observed status + evidence.
- `REG-MHP-0046-EDGE` — replay/idempotency: check `Create versioned form definition schema` and record observed status + evidence.
- `REG-MHP-0046-MOBILE` — integrated parity/latency: check `Create versioned form definition schema` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
