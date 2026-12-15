# Test obligations — MHP-0203

## MHP-0203-POS
**Input:** authorized nominal fixture
**Expected:** Given authorized actor and valid typed DeedDeduplicator input, when deduplicate amended sale records runs, then deduplicate by SRO, document number, year, parties hash and correction chain.
**Status:** NOT RUN

## MHP-0203-NEG
**Input:** invalid, stale or contradictory fixture
**Expected:** Given incomplete, stale, conflicting, unsupported or invalid evidence, when request is evaluated, then do not double-count revised registrations or repeat imports.
**Status:** NOT RUN

## MHP-0203-AUTH
**Input:** cross-account and unauthenticated actor
**Expected:** Given a guest, unrelated buyer/seller, wrong tenant or expired consent, when protected information is requested, then reject with no PII leak or state change.
**Status:** NOT RUN

## MHP-0203-EMPTY
**Input:** empty/unavailable/unlicensed data
**Expected:** Given zero data or an unavailable/unlicensed provider, when results are shown, then the UI/API returns an explicit Not available/Insufficient evidence status; never a fabricated zero, verified badge, legal guarantee or sold median.
**Status:** NOT RUN

## MHP-0203-PARITY
**Input:** web + native typed contract, or documented N/A
**Expected:** Given approved shared contract fixtures, when web and mobile consume them, then units, filters, statuses and errors are consistent; not-applicable components document the reason.
**Status:** NOT RUN


## V3 test evidence expansion
- `MHP-0203-POS` — happy: check `Deduplicate amended sale records` and record observed status + evidence.
- `MHP-0203-NEG` — invalid data: check `Deduplicate amended sale records` and record observed status + evidence.
- `MHP-0203-AUTH` — cross-user RBAC: check `Deduplicate amended sale records` and record observed status + evidence.
- `MHP-0203-EMPTY` — replay/idempotency: check `Deduplicate amended sale records` and record observed status + evidence.
- `MHP-0203-PARITY` — integrated parity/latency: check `Deduplicate amended sale records` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
