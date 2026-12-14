# Test contract — MHP-0186

- `T-MHP-0186-POS` — authorized valid scenario: Checklist includes secret rotation, backups, CI status and external approvals.
- `T-MHP-0186-NEG` — invalid/edge scenario: Reject production deploy without owner signoff.
- `T-MHP-0186-AUTH` — unauthorized/non-owner attempt: fail without leaking data or side effects; for documentation require review/signoff evidence.

## Evidence required to mark Done
Record test command, result, timestamp, tested commit SHA, reviewer and exact `Files Changed` in source CSV. If tests cannot execute without an unapproved external connection, mark **Blocked** with failing dependency and a local mock option; never say Passed.

## V3 test evidence expansion
- `T-MHP-0186-POS` — happy: check `Create production deployment checklist` and record observed status + evidence.
- `T-MHP-0186-NEG` — invalid data: check `Create production deployment checklist` and record observed status + evidence.
- `T-MHP-0186-AUTH` — cross-user RBAC: check `Create production deployment checklist` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
