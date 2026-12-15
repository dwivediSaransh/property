# MHP-0533 — test plan

**No tests have been executed by this planning pass.** All fixtures are synthetic.

| ID | Arrange | Expected | Evidence |
|---|---|---|---|
| MHP-0533-HAPPY | Authorized actor valid fixture | No fake empty values; GraphQL response and typed UI state per screen contract | Result + expected persisted/read state |
| MHP-0533-INVALID | Malformed fields, contradictory area units or missing required field | Typed INVALID_INPUT; no unintended persistence | Error ID + unchanged state |
| MHP-0533-DENIED | Guest / cross-account / unauthorized staff role | FORBIDDEN; no PII or side effects | 403 / resolver exception + audit evidence |
| MHP-0533-MISSING | Missing record, source rights or unavailable source | Typed NOT_FOUND / UNAVAILABLE; never invent a value | Null-safe UI state or explicit blocking reason |
| MHP-0533-RETRY | Duplicate submission or network retry | Stable idempotent result; no double charge/lead/listing | Database count or event log |
| MHP-0533-REGRESSION | Existing relevant fixture and approved contract | Earlier story behavior remains identical | CI + screenshot or schema comparison |

## Bound UI/API field checks
- `HOME-C01` Location search: value `search.localityQuery` → `featuredListings` `featuredListings`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `HOME-C02` Buy / Sell tabs: value `view.intent` → `featuredListings` `featuredListings`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `HOME-C03` Property type: value `filters.propertyType` → `featuredListings` `featuredListings`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `HOME-C04` Recently listed: value `featured.items` → `featuredListings` `featuredListings`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `HOME-F01` Location / society / landmark: value `search.query` → `featuredListings` `featuredListings`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `HOME-F02` Property type: value `filters.propertyType` → `featuredListings` `featuredListings`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `HOME-F03` Budget range: value `filters.budget` → `featuredListings` `featuredListings`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `HOME-CTA` Primary Button: value `ui.primaryAction` → `navigateToResults` `featuredListings`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.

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
