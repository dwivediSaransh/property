# Test contract — MHP-0166

- `T-MHP-0166-POS` — authorized valid scenario: Navigation separates auth, buyer, seller and app settings stacks.
- `T-MHP-0166-NEG` — invalid/edge scenario: Reject unauthorized deep link.
- `T-MHP-0166-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.


## V2 product regression — 2026-10-30
Native shell has buyer/seller roles and deep-link handling with Android back navigation and iOS safe areas.

- `REG-MHP-0166-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0166-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 test evidence expansion
- `T-MHP-0166-POS` — happy: check `Bootstrap React Native navigation shell` and record observed status + evidence.
- `T-MHP-0166-NEG` — invalid data: check `Bootstrap React Native navigation shell` and record observed status + evidence.
- `T-MHP-0166-AUTH` — cross-user RBAC: check `Bootstrap React Native navigation shell` and record observed status + evidence.
- `REG-MHP-0166-EDGE` — replay/idempotency: check `Bootstrap React Native navigation shell` and record observed status + evidence.
- `REG-MHP-0166-MOBILE` — integrated parity/latency: check `Bootstrap React Native navigation shell` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
