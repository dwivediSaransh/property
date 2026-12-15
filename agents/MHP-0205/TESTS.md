# Test obligations — MHP-0205

## MHP-0205-POS
**Input:** authorized nominal fixture
**Expected:** Given authorized actor and valid typed MarketAggregate input, when build rolling median comparable aggregate runs, then compute observed median, p25/p75, n, period, class, confidence, area unit.
**Status:** NOT RUN

## MHP-0205-NEG
**Input:** invalid, stale or contradictory fixture
**Expected:** Given incomplete, stale, conflicting, unsupported or invalid evidence, when request is evaluated, then below k=10 matching sales show insufficient evidence and no median.
**Status:** NOT RUN

## MHP-0205-AUTH
**Input:** cross-account and unauthenticated actor
**Expected:** Given a guest, unrelated buyer/seller, wrong tenant or expired consent, when protected information is requested, then reject with no PII leak or state change.
**Status:** NOT RUN

## MHP-0205-EMPTY
**Input:** empty/unavailable/unlicensed data
**Expected:** Given zero data or an unavailable/unlicensed provider, when results are shown, then the UI/API returns an explicit Not available/Insufficient evidence status; never a fabricated zero, verified badge, legal guarantee or sold median.
**Status:** NOT RUN

## MHP-0205-PARITY
**Input:** web + native typed contract, or documented N/A
**Expected:** Given approved shared contract fixtures, when web and mobile consume them, then units, filters, statuses and errors are consistent; not-applicable components document the reason.
**Status:** NOT RUN


## V3 test evidence expansion
- `MHP-0205-POS` — happy: check `Build rolling median comparable aggregate` and record observed status + evidence.
- `MHP-0205-NEG` — invalid data: check `Build rolling median comparable aggregate` and record observed status + evidence.
- `MHP-0205-AUTH` — cross-user RBAC: check `Build rolling median comparable aggregate` and record observed status + evidence.
- `MHP-0205-EMPTY` — replay/idempotency: check `Build rolling median comparable aggregate` and record observed status + evidence.
- `MHP-0205-PARITY` — integrated parity/latency: check `Build rolling median comparable aggregate` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
