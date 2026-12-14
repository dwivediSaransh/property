# Test contract — MHP-0177

- `T-MHP-0177-POS` — authorized valid scenario: Fixture generates rural, urban, commercial properties without real PII.
- `T-MHP-0177-NEG` — invalid/edge scenario: Reject unseeded nondeterministic fixture.
- `T-MHP-0177-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.


## V2 product regression — 2026-10-30
Fixtures use fictional Maharashtra IDs and synthetic transactions, no real PII or scraped protected government data.

- `REG-MHP-0177-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0177-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 test evidence expansion
- `T-MHP-0177-POS` — happy: check `Define synthetic Maharashtra fixture factory` and record observed status + evidence.
- `T-MHP-0177-NEG` — invalid data: check `Define synthetic Maharashtra fixture factory` and record observed status + evidence.
- `T-MHP-0177-AUTH` — cross-user RBAC: check `Define synthetic Maharashtra fixture factory` and record observed status + evidence.
- `REG-MHP-0177-EDGE` — replay/idempotency: check `Define synthetic Maharashtra fixture factory` and record observed status + evidence.
- `REG-MHP-0177-MOBILE` — integrated parity/latency: check `Define synthetic Maharashtra fixture factory` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
