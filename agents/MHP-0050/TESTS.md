# Test contract — MHP-0050

- `T-MHP-0050-POS` — authorized valid scenario: Web renderer switches fields by category and form version.
- `T-MHP-0050-NEG` — invalid/edge scenario: Reject submission of hidden or obsolete field values.
- `T-MHP-0050-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.


## V2 product regression — 2026-10-30
Validate conditional form fields on the server as well as UI; reject stale schema versions and preserve drafts.

- `REG-MHP-0050-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0050-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 test evidence expansion
- `T-MHP-0050-POS` — happy: check `Render schema-driven listing form` and record observed status + evidence.
- `T-MHP-0050-NEG` — invalid data: check `Render schema-driven listing form` and record observed status + evidence.
- `T-MHP-0050-AUTH` — cross-user RBAC: check `Render schema-driven listing form` and record observed status + evidence.
- `REG-MHP-0050-EDGE` — replay/idempotency: check `Render schema-driven listing form` and record observed status + evidence.
- `REG-MHP-0050-MOBILE` — integrated parity/latency: check `Render schema-driven listing form` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
