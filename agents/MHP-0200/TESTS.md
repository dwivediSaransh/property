# Test obligations — MHP-0200

## MHP-0200-POS
**Input:** authorized nominal fixture
**Expected:** Given authorized actor and valid typed MarketCoverageMatrix input, when publish honest data availability matrix runs, then describe available/unavailable data by district, SRO, month, class, source and last refresh.
**Status:** NOT RUN

## MHP-0200-NEG
**Input:** invalid, stale or contradictory fixture
**Expected:** Given incomplete, stale, conflicting, unsupported or invalid evidence, when request is evaluated, then no unsupported claim of live state-wide or locality-level monthly registrations.
**Status:** NOT RUN

## MHP-0200-AUTH
**Input:** cross-account and unauthenticated actor
**Expected:** Given a guest, unrelated buyer/seller, wrong tenant or expired consent, when protected information is requested, then reject with no PII leak or state change.
**Status:** NOT RUN

## MHP-0200-EMPTY
**Input:** empty/unavailable/unlicensed data
**Expected:** Given zero data or an unavailable/unlicensed provider, when results are shown, then the UI/API returns an explicit Not available/Insufficient evidence status; never a fabricated zero, verified badge, legal guarantee or sold median.
**Status:** NOT RUN

## MHP-0200-PARITY
**Input:** web + native typed contract, or documented N/A
**Expected:** Given approved shared contract fixtures, when web and mobile consume them, then units, filters, statuses and errors are consistent; not-applicable components document the reason.
**Status:** NOT RUN


## V3 test evidence expansion
- `MHP-0200-POS` — happy: check `Publish honest data availability matrix` and record observed status + evidence.
- `MHP-0200-NEG` — invalid data: check `Publish honest data availability matrix` and record observed status + evidence.
- `MHP-0200-AUTH` — cross-user RBAC: check `Publish honest data availability matrix` and record observed status + evidence.
- `MHP-0200-EMPTY` — replay/idempotency: check `Publish honest data availability matrix` and record observed status + evidence.
- `MHP-0200-PARITY` — integrated parity/latency: check `Publish honest data availability matrix` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
