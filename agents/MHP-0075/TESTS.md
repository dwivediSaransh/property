# Test contract — MHP-0075

- `T-MHP-0075-POS` — authorized valid scenario: Dashboard groups new, accepted and declined lead states.
- `T-MHP-0075-NEG` — invalid/edge scenario: Reject stale lead controls after declined state.
- `T-MHP-0075-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.


## V2 product regression — 2026-10-30
Lead panel separates interested, contacted and qualified; masked contact until allowed, anti-spam controls and audit.

- `REG-MHP-0075-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0075-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 test evidence expansion
- `T-MHP-0075-POS` — happy: check `Build lead dashboard panel` and record observed status + evidence.
- `T-MHP-0075-NEG` — invalid data: check `Build lead dashboard panel` and record observed status + evidence.
- `T-MHP-0075-AUTH` — cross-user RBAC: check `Build lead dashboard panel` and record observed status + evidence.
- `REG-MHP-0075-EDGE` — replay/idempotency: check `Build lead dashboard panel` and record observed status + evidence.
- `REG-MHP-0075-MOBILE` — integrated parity/latency: check `Build lead dashboard panel` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
