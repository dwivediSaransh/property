# Test contract — MHP-0006

- `T-MHP-0006-POS` — authorized valid scenario: UI wording differentiates document review from legal certification.
- `T-MHP-0006-NEG` — invalid/edge scenario: Reject claims of guaranteed clear title.
- `T-MHP-0006-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.


## V2 product regression — 2026-10-30
Treat property verified as evidence-check status, not certified title; prohibit unqualified clear-title and no-litigation promises; version buyer disclosures.

- `REG-MHP-0006-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0006-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 test evidence expansion
- `T-MHP-0006-POS` — happy: check `Write legal claims policy` and record observed status + evidence.
- `T-MHP-0006-NEG` — invalid data: check `Write legal claims policy` and record observed status + evidence.
- `T-MHP-0006-AUTH` — cross-user RBAC: check `Write legal claims policy` and record observed status + evidence.
- `REG-MHP-0006-EDGE` — replay/idempotency: check `Write legal claims policy` and record observed status + evidence.
- `REG-MHP-0006-MOBILE` — integrated parity/latency: check `Write legal claims policy` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
