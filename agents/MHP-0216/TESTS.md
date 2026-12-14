# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0216

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Five steps: role+contact; location/parcel clues; property details; photos optional; preview+consent. Show separate platform research status after submission.

**Latest acceptance:** Given seller supplies no documents, when completing wizard, then listing can enter moderation. Given missing photo, seller can still save draft. Given seller not assessed, listing must not show verified badge.

**Latest hard dependencies:** MHP-0215;MHP-0034;MHP-0050;MHP-0439

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Test obligations — MHP-0216

## MHP-0216-POS
**Input:** authorized nominal fixture
**Expected:** Given authorized actor and valid typed SellerWizard input, when build five-step seller listing wizard web runs, then role > location/parcel > category fields > media/evidence > review/submit with draft autosave.
**Status:** NOT RUN

## MHP-0216-NEG
**Input:** invalid, stale or contradictory fixture
**Expected:** Given incomplete, stale, conflicting, unsupported or invalid evidence, when request is evaluated, then draft survives navigation; blocked seller authority prevents publish.
**Status:** NOT RUN

## MHP-0216-AUTH
**Input:** cross-account and unauthenticated actor
**Expected:** Given a guest, unrelated buyer/seller, wrong tenant or expired consent, when protected information is requested, then reject with no PII leak or state change.
**Status:** NOT RUN

## MHP-0216-EMPTY
**Input:** empty/unavailable/unlicensed data
**Expected:** Given zero data or an unavailable/unlicensed provider, when results are shown, then the UI/API returns an explicit Not available/Insufficient evidence status; never a fabricated zero, verified badge, legal guarantee or sold median.
**Status:** NOT RUN

## MHP-0216-PARITY
**Input:** web + native typed contract, or documented N/A
**Expected:** Given approved shared contract fixtures, when web and mobile consume them, then units, filters, statuses and errors are consistent; not-applicable components document the reason.
**Status:** NOT RUN


## V3 test evidence expansion
- `MHP-0216-POS` — happy: check `Build five-step seller listing wizard web` and record observed status + evidence.
- `MHP-0216-NEG` — invalid data: check `Build five-step seller listing wizard web` and record observed status + evidence.
- `MHP-0216-AUTH` — cross-user RBAC: check `Build five-step seller listing wizard web` and record observed status + evidence.
- `MHP-0216-EMPTY` — replay/idempotency: check `Build five-step seller listing wizard web` and record observed status + evidence.
- `MHP-0216-PARITY` — integrated parity/latency: check `Build five-step seller listing wizard web` and record observed status + evidence.

Use actual test runner discovered in repository. Prefer `dotnet test` for C# projects; web `npm test` / Playwright after checking scripts; native platform test runner after checking configuration. **No tests have been run for this backlog update.**
