# Test obligations — MHP-0206

## MHP-0206-POS
**Input:** authorized nominal fixture
**Expected:** Given authorized actor and valid typed MonthlyDeedCount input, when build month-by-month registered-sale count runs, then count unique eligible sale deeds grouped by registered month and scoped geographies.
**Status:** NOT RUN

## MHP-0206-NEG
**Input:** invalid, stale or contradictory fixture
**Expected:** Given incomplete, stale, conflicting, unsupported or invalid evidence, when request is evaluated, then do not confuse all registered documents, booked deals or listings with actual sales.
**Status:** NOT RUN

## MHP-0206-AUTH
**Input:** cross-account and unauthenticated actor
**Expected:** Given a guest, unrelated buyer/seller, wrong tenant or expired consent, when protected information is requested, then reject with no PII leak or state change.
**Status:** NOT RUN

## MHP-0206-EMPTY
**Input:** empty/unavailable/unlicensed data
**Expected:** Given zero data or an unavailable/unlicensed provider, when results are shown, then the UI/API returns an explicit Not available/Insufficient evidence status; never a fabricated zero, verified badge, legal guarantee or sold median.
**Status:** NOT RUN

## MHP-0206-PARITY
**Input:** web + native typed contract, or documented N/A
**Expected:** Given approved shared contract fixtures, when web and mobile consume them, then units, filters, statuses and errors are consistent; not-applicable components document the reason.
**Status:** NOT RUN


## V3 test evidence expansion
- `MHP-0206-POS` — happy: check `Build month-by-month registered-sale count` and record observed status + evidence.
- `MHP-0206-NEG` — invalid data: check `Build month-by-month registered-sale count` and record observed status + evidence.
- `MHP-0206-AUTH` — cross-user RBAC: check `Build month-by-month registered-sale count` and record observed status + evidence.
- `MHP-0206-EMPTY` — replay/idempotency: check `Build month-by-month registered-sale count` and record observed status + evidence.
- `MHP-0206-PARITY` — integrated parity/latency: check `Build month-by-month registered-sale count` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
