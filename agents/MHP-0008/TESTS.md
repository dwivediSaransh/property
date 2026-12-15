# Test contract — MHP-0008

- `T-MHP-0008-POS` — authorized valid scenario: Consent matrix maps actor, purpose, retention and revocation to evidence.
- `T-MHP-0008-NEG` — invalid/edge scenario: Reject processing without recorded lawful basis.
- `T-MHP-0008-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.


## V2 product regression — 2026-10-30
Record seller consent, permitted processing, private-document visibility, buyer access scope, redaction, and revocation propagation.

- `REG-MHP-0008-EDGE`: execute supported flow with invalid, conflicting, sparse and stale inputs; assert safe fallback.
- `REG-MHP-0008-MOBILE`: verify shared contract/accessible rendering on web responsive and React Native equivalent (or record not applicable with reason).

## V3 test evidence expansion
- `T-MHP-0008-POS` — happy: check `Define consent and lawful basis checklist` and record observed status + evidence.
- `T-MHP-0008-NEG` — invalid data: check `Define consent and lawful basis checklist` and record observed status + evidence.
- `T-MHP-0008-AUTH` — cross-user RBAC: check `Define consent and lawful basis checklist` and record observed status + evidence.
- `REG-MHP-0008-EDGE` — replay/idempotency: check `Define consent and lawful basis checklist` and record observed status + evidence.
- `REG-MHP-0008-MOBILE` — integrated parity/latency: check `Define consent and lawful basis checklist` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
