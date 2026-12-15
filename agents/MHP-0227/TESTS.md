# Test obligations — MHP-0227

## MHP-0227-POS
**Input:** authorized nominal fixture
**Expected:** Given authorized actor and valid typed TitleStatusText input, when define title-chain status templates runs, then display chain reviewed/needs review and counsel opinion where supplied and qualified.
**Status:** NOT RUN

## MHP-0227-NEG
**Input:** invalid, stale or contradictory fixture
**Expected:** Given incomplete, stale, conflicting, unsupported or invalid evidence, when request is evaluated, then never claim government-certified clear title or legal opinion by platform.
**Status:** NOT RUN

## MHP-0227-AUTH
**Input:** cross-account and unauthenticated actor
**Expected:** Given a guest, unrelated buyer/seller, wrong tenant or expired consent, when protected information is requested, then reject with no PII leak or state change.
**Status:** NOT RUN

## MHP-0227-EMPTY
**Input:** empty/unavailable/unlicensed data
**Expected:** Given zero data or an unavailable/unlicensed provider, when results are shown, then the UI/API returns an explicit Not available/Insufficient evidence status; never a fabricated zero, verified badge, legal guarantee or sold median.
**Status:** NOT RUN

## MHP-0227-PARITY
**Input:** web + native typed contract, or documented N/A
**Expected:** Given approved shared contract fixtures, when web and mobile consume them, then units, filters, statuses and errors are consistent; not-applicable components document the reason.
**Status:** NOT RUN


## V3 test evidence expansion
- `MHP-0227-POS` — happy: check `Define title-chain status templates` and record observed status + evidence.
- `MHP-0227-NEG` — invalid data: check `Define title-chain status templates` and record observed status + evidence.
- `MHP-0227-AUTH` — cross-user RBAC: check `Define title-chain status templates` and record observed status + evidence.
- `MHP-0227-EMPTY` — replay/idempotency: check `Define title-chain status templates` and record observed status + evidence.
- `MHP-0227-PARITY` — integrated parity/latency: check `Define title-chain status templates` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
