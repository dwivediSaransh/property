# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0218

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Mobile parity with web: declared property data, optional photos, contact opt-in, resumable draft; no title/ID/deed upload gate.

**Latest acceptance:** Given permissions denied, when seller saves without photos/documents, then progress succeeds. Given offline save, when reconnected, then no auto-publication without explicit consent. No verified claim before staff review.

**Latest hard dependencies:** MHP-0217;MHP-0167;MHP-0439

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Test obligations — MHP-0218

## MHP-0218-POS
**Input:** authorized nominal fixture
**Expected:** Given authorized actor and valid typed MobileSellerWizard input, when implement mobile conditional seller wizard runs, then step and backend validation parity across land/flat/commercial, save drafts and upload.
**Status:** NOT RUN

## MHP-0218-NEG
**Input:** invalid, stale or contradictory fixture
**Expected:** Given incomplete, stale, conflicting, unsupported or invalid evidence, when request is evaluated, then denied camera/photo permission allows file picker or later upload.
**Status:** NOT RUN

## MHP-0218-AUTH
**Input:** cross-account and unauthenticated actor
**Expected:** Given a guest, unrelated buyer/seller, wrong tenant or expired consent, when protected information is requested, then reject with no PII leak or state change.
**Status:** NOT RUN

## MHP-0218-EMPTY
**Input:** empty/unavailable/unlicensed data
**Expected:** Given zero data or an unavailable/unlicensed provider, when results are shown, then the UI/API returns an explicit Not available/Insufficient evidence status; never a fabricated zero, verified badge, legal guarantee or sold median.
**Status:** NOT RUN

## MHP-0218-PARITY
**Input:** web + native typed contract, or documented N/A
**Expected:** Given approved shared contract fixtures, when web and mobile consume them, then units, filters, statuses and errors are consistent; not-applicable components document the reason.
**Status:** NOT RUN


## V3 test evidence expansion
- `MHP-0218-POS` — happy: check `Implement mobile conditional seller wizard` and record observed status + evidence.
- `MHP-0218-NEG` — invalid data: check `Implement mobile conditional seller wizard` and record observed status + evidence.
- `MHP-0218-AUTH` — cross-user RBAC: check `Implement mobile conditional seller wizard` and record observed status + evidence.
- `MHP-0218-EMPTY` — replay/idempotency: check `Implement mobile conditional seller wizard` and record observed status + evidence.
- `MHP-0218-PARITY` — integrated parity/latency: check `Implement mobile conditional seller wizard` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
