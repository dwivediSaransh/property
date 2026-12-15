# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0268

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Agent/developer self-declares mandate or representation role; internal staff checks authority via permitted sources or lawful direct confirmation. No deed or mandate file mandatory in app.

**Latest acceptance:** Given no uploaded mandate, form submits with authority=Unconfirmed. Given reviewer did not verify representation, do not show authorized badge. Given impersonation complaint, suspend and investigate.

**Latest hard dependencies:** MHP-0267;MHP-0439

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Executable test specification — MHP-0268

No test has been run. Use synthetic test fixtures with no government source scraping.

- `MHP-0268-POS` — happy: check `Add agent mandate and builder authorization capture` and record observed status + evidence.
- `MHP-0268-NEG` — invalid data: check `Add agent mandate and builder authorization capture` and record observed status + evidence.
- `MHP-0268-AUTH` — cross-user RBAC: check `Add agent mandate and builder authorization capture` and record observed status + evidence.
- `MHP-0268-REPLAY` — replay/idempotency: check `Add agent mandate and builder authorization capture` and record observed status + evidence.
- `MHP-0268-E2E` — integrated parity/latency: check `Add agent mandate and builder authorization capture` and record observed status + evidence.

## Example arrange/act/assert trace
```text
Arrange: synthetic actor with permitted role, approved state, typed input.
Act: call SubmitMandate(sellerId,listingId,evidenceId,expiry).
Assert: ReviewState; Agent/developer claims become PendingReview until evidence is checked. Implement only the declared file/contract plus its closest tests.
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
