# Test obligations — MHP-0196

## MHP-0196-POS
**Input:** authorized nominal fixture
**Expected:** Given authorized actor and valid typed RegisteredSale input, when define registered-sale transaction schema runs, then model registration date, sale-consideration, area, parcel, instrument type and geocoding confidence.
**Status:** NOT RUN

## MHP-0196-NEG
**Input:** invalid, stale or contradictory fixture
**Expected:** Given incomplete, stale, conflicting, unsupported or invalid evidence, when request is evaluated, then non-sale deeds, zero-area and invalid amount cannot become price comparables.
**Status:** NOT RUN

## MHP-0196-AUTH
**Input:** cross-account and unauthenticated actor
**Expected:** Given a guest, unrelated buyer/seller, wrong tenant or expired consent, when protected information is requested, then reject with no PII leak or state change.
**Status:** NOT RUN

## MHP-0196-EMPTY
**Input:** empty/unavailable/unlicensed data
**Expected:** Given zero data or an unavailable/unlicensed provider, when results are shown, then the UI/API returns an explicit Not available/Insufficient evidence status; never a fabricated zero, verified badge, legal guarantee or sold median.
**Status:** NOT RUN

## MHP-0196-PARITY
**Input:** web + native typed contract, or documented N/A
**Expected:** Given approved shared contract fixtures, when web and mobile consume them, then units, filters, statuses and errors are consistent; not-applicable components document the reason.
**Status:** NOT RUN


## V3 test evidence expansion
- `MHP-0196-POS` — happy: check `Define registered-sale transaction schema` and record observed status + evidence.
- `MHP-0196-NEG` — invalid data: check `Define registered-sale transaction schema` and record observed status + evidence.
- `MHP-0196-AUTH` — cross-user RBAC: check `Define registered-sale transaction schema` and record observed status + evidence.
- `MHP-0196-EMPTY` — replay/idempotency: check `Define registered-sale transaction schema` and record observed status + evidence.
- `MHP-0196-PARITY` — integrated parity/latency: check `Define registered-sale transaction schema` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
