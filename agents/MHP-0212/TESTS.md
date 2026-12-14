# Test obligations — MHP-0212

## MHP-0212-POS
**Input:** authorized nominal fixture
**Expected:** Given authorized actor and valid typed LocationChips input, when implement three-locality search chips runs, then select up to three district/locality/landmark chips with alias disambiguation.
**Status:** NOT RUN

## MHP-0212-NEG
**Input:** invalid, stale or contradictory fixture
**Expected:** Given incomplete, stale, conflicting, unsupported or invalid evidence, when request is evaluated, then reject fourth selection, wrong district alias and duplicates without losing filters.
**Status:** NOT RUN

## MHP-0212-AUTH
**Input:** cross-account and unauthenticated actor
**Expected:** Given a guest, unrelated buyer/seller, wrong tenant or expired consent, when protected information is requested, then reject with no PII leak or state change.
**Status:** NOT RUN

## MHP-0212-EMPTY
**Input:** empty/unavailable/unlicensed data
**Expected:** Given zero data or an unavailable/unlicensed provider, when results are shown, then the UI/API returns an explicit Not available/Insufficient evidence status; never a fabricated zero, verified badge, legal guarantee or sold median.
**Status:** NOT RUN

## MHP-0212-PARITY
**Input:** web + native typed contract, or documented N/A
**Expected:** Given approved shared contract fixtures, when web and mobile consume them, then units, filters, statuses and errors are consistent; not-applicable components document the reason.
**Status:** NOT RUN


## V3 test evidence expansion
- `MHP-0212-POS` — happy: check `Implement three-locality search chips` and record observed status + evidence.
- `MHP-0212-NEG` — invalid data: check `Implement three-locality search chips` and record observed status + evidence.
- `MHP-0212-AUTH` — cross-user RBAC: check `Implement three-locality search chips` and record observed status + evidence.
- `MHP-0212-EMPTY` — replay/idempotency: check `Implement three-locality search chips` and record observed status + evidence.
- `MHP-0212-PARITY` — integrated parity/latency: check `Implement three-locality search chips` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
