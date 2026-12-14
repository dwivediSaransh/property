# Test contract — MHP-0179

- `T-MHP-0179-POS` — authorized valid scenario: Smoke covers seller draft, moderation, search and buyer save.
- `T-MHP-0179-NEG` — invalid/edge scenario: Reject public draft appearing in search.
- `T-MHP-0179-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.


## V2 product regression — 2026-10-30
End-to-end smoke includes buyer search > land filters > listing > verification > contact > opt-in, on web and mobile.

- `REG-MHP-0179-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0179-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 test evidence expansion
- `T-MHP-0179-POS` — happy: check `Implement buyer-seller listing E2E smoke` and record observed status + evidence.
- `T-MHP-0179-NEG` — invalid data: check `Implement buyer-seller listing E2E smoke` and record observed status + evidence.
- `T-MHP-0179-AUTH` — cross-user RBAC: check `Implement buyer-seller listing E2E smoke` and record observed status + evidence.
- `REG-MHP-0179-EDGE` — replay/idempotency: check `Implement buyer-seller listing E2E smoke` and record observed status + evidence.
- `REG-MHP-0179-MOBILE` — integrated parity/latency: check `Implement buyer-seller listing E2E smoke` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
