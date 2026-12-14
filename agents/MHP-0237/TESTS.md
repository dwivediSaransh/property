# Test obligations — MHP-0237

## MHP-0237-POS
**Input:** authorized nominal fixture
**Expected:** Given authorized actor and valid typed BuyerOffer input, when define nonbinding offer and negotiation record runs, then store price, area basis, validity, conditional terms and party acknowledgement.
**Status:** NOT RUN

## MHP-0237-NEG
**Input:** invalid, stale or contradictory fixture
**Expected:** Given incomplete, stale, conflicting, unsupported or invalid evidence, when request is evaluated, then display Not a registered sale or contract; expired offer cannot be accepted.
**Status:** NOT RUN

## MHP-0237-AUTH
**Input:** cross-account and unauthenticated actor
**Expected:** Given a guest, unrelated buyer/seller, wrong tenant or expired consent, when protected information is requested, then reject with no PII leak or state change.
**Status:** NOT RUN

## MHP-0237-EMPTY
**Input:** empty/unavailable/unlicensed data
**Expected:** Given zero data or an unavailable/unlicensed provider, when results are shown, then the UI/API returns an explicit Not available/Insufficient evidence status; never a fabricated zero, verified badge, legal guarantee or sold median.
**Status:** NOT RUN

## MHP-0237-PARITY
**Input:** web + native typed contract, or documented N/A
**Expected:** Given approved shared contract fixtures, when web and mobile consume them, then units, filters, statuses and errors are consistent; not-applicable components document the reason.
**Status:** NOT RUN


## V3 test evidence expansion
- `MHP-0237-POS` — happy: check `Define nonbinding offer and negotiation record` and record observed status + evidence.
- `MHP-0237-NEG` — invalid data: check `Define nonbinding offer and negotiation record` and record observed status + evidence.
- `MHP-0237-AUTH` — cross-user RBAC: check `Define nonbinding offer and negotiation record` and record observed status + evidence.
- `MHP-0237-EMPTY` — replay/idempotency: check `Define nonbinding offer and negotiation record` and record observed status + evidence.
- `MHP-0237-PARITY` — integrated parity/latency: check `Define nonbinding offer and negotiation record` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
