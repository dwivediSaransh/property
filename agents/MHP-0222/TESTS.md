# Test obligations — MHP-0222

## MHP-0222-POS
**Input:** authorized nominal fixture
**Expected:** Given authorized actor and valid typed DiscoveryBudget input, when add search performance and state budgets runs, then record p95 typed search and map viewport budgets with pagination and cancellation.
**Status:** NOT RUN

## MHP-0222-NEG
**Input:** invalid, stale or contradictory fixture
**Expected:** Given incomplete, stale, conflicting, unsupported or invalid evidence, when request is evaluated, then search does not issue uncontrolled requests while typing or loading pins.
**Status:** NOT RUN

## MHP-0222-AUTH
**Input:** cross-account and unauthenticated actor
**Expected:** Given a guest, unrelated buyer/seller, wrong tenant or expired consent, when protected information is requested, then reject with no PII leak or state change.
**Status:** NOT RUN

## MHP-0222-EMPTY
**Input:** empty/unavailable/unlicensed data
**Expected:** Given zero data or an unavailable/unlicensed provider, when results are shown, then the UI/API returns an explicit Not available/Insufficient evidence status; never a fabricated zero, verified badge, legal guarantee or sold median.
**Status:** NOT RUN

## MHP-0222-PARITY
**Input:** web + native typed contract, or documented N/A
**Expected:** Given approved shared contract fixtures, when web and mobile consume them, then units, filters, statuses and errors are consistent; not-applicable components document the reason.
**Status:** NOT RUN


## V3 test evidence expansion
- `MHP-0222-POS` — happy: check `Add search performance and state budgets` and record observed status + evidence.
- `MHP-0222-NEG` — invalid data: check `Add search performance and state budgets` and record observed status + evidence.
- `MHP-0222-AUTH` — cross-user RBAC: check `Add search performance and state budgets` and record observed status + evidence.
- `MHP-0222-EMPTY` — replay/idempotency: check `Add search performance and state budgets` and record observed status + evidence.
- `MHP-0222-PARITY` — integrated parity/latency: check `Add search performance and state budgets` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
