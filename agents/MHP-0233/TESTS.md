# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0233

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Allow buyer inquiry to opted-in seller on moderated listing even if independent research pending; status stays visible. Do not assert seller is legal owner.

**Latest acceptance:** Given active moderated seller-consented listing, when buyer inquires, then privacy-safe contact routed. Given research pending, inquiry allowed but status shown. Given seller opted out or listing suspended, then reject.

**Latest hard dependencies:** MHP-0076;MHP-0129;MHP-0222;MHP-0232;MHP-0427

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Test obligations — MHP-0233

## MHP-0233-POS
**Input:** authorized nominal fixture
**Expected:** Given authorized actor and valid typed ContactEligibility input, when define buyer-owner contact eligibility runs, then use authenticated role, seller authority, moderation, opt-in and rate limiting.
**Status:** NOT RUN

## MHP-0233-NEG
**Input:** invalid, stale or contradictory fixture
**Expected:** Given incomplete, stale, conflicting, unsupported or invalid evidence, when request is evaluated, then unpublished, suspended or unverified-authority listing cannot expose seller PII.
**Status:** NOT RUN

## MHP-0233-AUTH
**Input:** cross-account and unauthenticated actor
**Expected:** Given a guest, unrelated buyer/seller, wrong tenant or expired consent, when protected information is requested, then reject with no PII leak or state change.
**Status:** NOT RUN

## MHP-0233-EMPTY
**Input:** empty/unavailable/unlicensed data
**Expected:** Given zero data or an unavailable/unlicensed provider, when results are shown, then the UI/API returns an explicit Not available/Insufficient evidence status; never a fabricated zero, verified badge, legal guarantee or sold median.
**Status:** NOT RUN

## MHP-0233-PARITY
**Input:** web + native typed contract, or documented N/A
**Expected:** Given approved shared contract fixtures, when web and mobile consume them, then units, filters, statuses and errors are consistent; not-applicable components document the reason.
**Status:** NOT RUN


## V3 test evidence expansion
- `MHP-0233-POS` — happy: check `Define buyer-owner contact eligibility` and record observed status + evidence.
- `MHP-0233-NEG` — invalid data: check `Define buyer-owner contact eligibility` and record observed status + evidence.
- `MHP-0233-AUTH` — cross-user RBAC: check `Define buyer-owner contact eligibility` and record observed status + evidence.
- `MHP-0233-EMPTY` — replay/idempotency: check `Define buyer-owner contact eligibility` and record observed status + evidence.
- `MHP-0233-PARITY` — integrated parity/latency: check `Define buyer-owner contact eligibility` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
