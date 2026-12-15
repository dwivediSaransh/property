# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0265

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Owner/co-owner/agent/developer selects declared role and self-certifies authority; backoffice checks independently. Inform users of optional field access consent.

**Latest acceptance:** Given role selection without attachments, when saving, then onboarding works. Given unconfirmed agent role, then badge does not imply authority verified. No escalated staff privileges granted.

**Latest hard dependencies:** MHP-0034;MHP-0050;MHP-0233;MHP-0439

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Executable test specification — MHP-0265

No test has been run. Use synthetic test fixtures with no government source scraping.

- `MHP-0265-POS` — happy: check `Create owner-agent-developer role routing and copy` and record observed status + evidence.
- `MHP-0265-NEG` — invalid data: check `Create owner-agent-developer role routing and copy` and record observed status + evidence.
- `MHP-0265-AUTH` — cross-user RBAC: check `Create owner-agent-developer role routing and copy` and record observed status + evidence.
- `MHP-0265-REPLAY` — replay/idempotency: check `Create owner-agent-developer role routing and copy` and record observed status + evidence.
- `MHP-0265-E2E` — integrated parity/latency: check `Create owner-agent-developer role routing and copy` and record observed status + evidence.

## Example arrange/act/assert trace
```text
Arrange: synthetic actor with permitted role, approved state, typed input.
Act: call RoleSelect(owner,agent,developer).
Assert: RoleFlow; Role routes display required evidence checklist and honest marketing claims. Implement only the declared file/contract plus its closest tests.
Negative: malformed/duplicate/stale/unlicensed request -> typed error with no partial write.
Security: other owner's listing ID or missing role -> denied; no data leak.
Replay: repeat with same idempotency key -> no duplicate side effects, conflict on changed request.
```

## Discover actual runner (don't invent success)
- C# code: inspect solution and run `dotnet test <actual-test-csproj> --filter <matching-test>` when available.
- Web: inspect `package.json`; run relevant Playwright/RTL/Vitest command; do not assume dependencies installed.
- React Native: run configured Jest/Detox/Maestro and record Android/iOS device info.
- Infra/docs: validate config schema and obtain named human signoff.
- Save command, stdout summary, commit SHA, reviewer, date, evidence location and rollback state.
