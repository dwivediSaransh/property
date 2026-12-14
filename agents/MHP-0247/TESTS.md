# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0247

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Publishing may require moderation, essential public fields, seller declaration, opt-in and anti-fraud review but not deed/7-12 uploads. Independent research determines separate badges.

**Latest acceptance:** Given valid moderated listing with no documents, when publication checked, then may publish as Not Independently Assessed. Given false verified claim, then reject or remove claim. Given no seller contact opt-in, then lead routing remains disabled.

**Latest hard dependencies:** MHP-0043;MHP-0062;MHP-0132;MHP-0427;MHP-0429

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Executable test specification — MHP-0247

No test has been run. Use synthetic test fixtures with no government source scraping.

- `MHP-0247-POS` — happy: check `Create listing publication eligibility projector` and record observed status + evidence.
- `MHP-0247-NEG` — invalid data: check `Create listing publication eligibility projector` and record observed status + evidence.
- `MHP-0247-AUTH` — cross-user RBAC: check `Create listing publication eligibility projector` and record observed status + evidence.
- `MHP-0247-REPLAY` — replay/idempotency: check `Create listing publication eligibility projector` and record observed status + evidence.
- `MHP-0247-E2E` — integrated parity/latency: check `Create listing publication eligibility projector` and record observed status + evidence.

## Example arrange/act/assert trace
```text
Arrange: synthetic actor with permitted role, approved state, typed input.
Act: call Evaluate(draftId,media,authority,moderation).
Assert: Reasons[]; Return exact field-level reasons a draft cannot be published. Implement only the declared file/contract plus its closest tests.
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
