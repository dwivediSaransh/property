# Test obligations — MHP-0229

## MHP-0229-POS
**Input:** authorized nominal fixture
**Expected:** Given authorized actor and valid typed MobileBuyerAnswerCards input, when build native five-question summary runs, then display identical wording/status and accessible source disclosures as web.
**Status:** NOT RUN

## MHP-0229-NEG
**Input:** invalid, stale or contradictory fixture
**Expected:** Given incomplete, stale, conflicting, unsupported or invalid evidence, when request is evaluated, then small screen truncation never hides critical limitation or action.
**Status:** NOT RUN

## MHP-0229-AUTH
**Input:** cross-account and unauthenticated actor
**Expected:** Given a guest, unrelated buyer/seller, wrong tenant or expired consent, when protected information is requested, then reject with no PII leak or state change.
**Status:** NOT RUN

## MHP-0229-EMPTY
**Input:** empty/unavailable/unlicensed data
**Expected:** Given zero data or an unavailable/unlicensed provider, when results are shown, then the UI/API returns an explicit Not available/Insufficient evidence status; never a fabricated zero, verified badge, legal guarantee or sold median.
**Status:** NOT RUN

## MHP-0229-PARITY
**Input:** web + native typed contract, or documented N/A
**Expected:** Given approved shared contract fixtures, when web and mobile consume them, then units, filters, statuses and errors are consistent; not-applicable components document the reason.
**Status:** NOT RUN


## V3 test evidence expansion
- `MHP-0229-POS` — happy: check `Build native five-question summary` and record observed status + evidence.
- `MHP-0229-NEG` — invalid data: check `Build native five-question summary` and record observed status + evidence.
- `MHP-0229-AUTH` — cross-user RBAC: check `Build native five-question summary` and record observed status + evidence.
- `MHP-0229-EMPTY` — replay/idempotency: check `Build native five-question summary` and record observed status + evidence.
- `MHP-0229-PARITY` — integrated parity/latency: check `Build native five-question summary` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
