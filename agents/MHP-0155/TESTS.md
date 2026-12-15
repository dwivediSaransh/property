# Test contract — MHP-0155

- `T-MHP-0155-POS` — authorized valid scenario: Runbook covers failed uploads, payment alerts, reviewer queues and error spikes.
- `T-MHP-0155-NEG` — invalid/edge scenario: Reject alert without owner and escalation route.
- `T-MHP-0155-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.

## V3 test evidence expansion
- `T-MHP-0155-POS` — happy: check `Define monitoring alert runbook` and record observed status + evidence.
- `T-MHP-0155-NEG` — invalid data: check `Define monitoring alert runbook` and record observed status + evidence.
- `T-MHP-0155-AUTH` — cross-user RBAC: check `Define monitoring alert runbook` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
