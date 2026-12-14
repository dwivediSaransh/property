# MHP-0534 — test plan

**No tests have been executed by this planning pass.** All fixtures are synthetic.

| ID | Arrange | Expected | Evidence |
|---|---|---|---|
| MHP-0534-HAPPY | Authorized actor valid fixture | No fake empty values; GraphQL response and typed UI state per screen contract | Result + expected persisted/read state |
| MHP-0534-INVALID | Malformed fields, contradictory area units or missing required field | Typed INVALID_INPUT; no unintended persistence | Error ID + unchanged state |
| MHP-0534-DENIED | Guest / cross-account / unauthorized staff role | FORBIDDEN; no PII or side effects | 403 / resolver exception + audit evidence |
| MHP-0534-MISSING | Missing record, source rights or unavailable source | Typed NOT_FOUND / UNAVAILABLE; never invent a value | Null-safe UI state or explicit blocking reason |
| MHP-0534-RETRY | Duplicate submission or network retry | Stable idempotent result; no double charge/lead/listing | Database count or event log |
| MHP-0534-REGRESSION | Existing relevant fixture and approved contract | Earlier story behavior remains identical | CI + screenshot or schema comparison |

## Bound UI/API field checks
- `RESULTS-C01` Location search: value `search.localityQuery` → `searchListings` `searchListings`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `RESULTS-C02` Filter sidebar: value `view.filterPanelOpen` → `searchListings` `searchListings`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `RESULTS-C03` Sort: value `filters.sort` → `searchListings` `searchListings`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `RESULTS-C04` Map/list toggle: value `view.displayMode` → `searchListings` `searchListings`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `RESULTS-F01` Location or survey number: value `search.locationOrSurvey` → `searchListings` `searchListings`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `RESULTS-F02` Property type: value `filters.propertyType` → `searchListings` `searchListings`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `RESULTS-F03` Price range: value `filters.price` → `searchListings` `searchListings`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `RESULTS-F04` Area range: value `filters.area` → `searchListings` `searchListings`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `RESULTS-CTA` Primary Button: value `ui.primaryAction` → `navigateToDetail` `searchListings`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.

## Real execution commands — use only if present in repository
```sh
# Discover scripts/projects first; don't assume these paths or commands exist.
cat package.json  # when Next.js/React Native repo exists
find . -name '*.sln' -o -name '*.csproj' | head
# dotnet test <discovered-test-project>
# npm run test -- --runInBand  (only if configured)
# npx playwright test <target-spec>  (only if configured)
```

## Completion rule
Only record PASS with command, observed output, commit SHA, target environment, tester, review. If unavailable, keep Not Run/Blocked. Do not treat a test-plan row as passed evidence.
