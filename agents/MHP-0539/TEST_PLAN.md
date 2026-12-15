# MHP-0539 — test plan

**No tests have been executed by this planning pass.** All fixtures are synthetic.

| ID | Arrange | Expected | Evidence |
|---|---|---|---|
| MHP-0539-HAPPY | Authorized actor valid fixture | No fake empty values; GraphQL response and typed UI state per screen contract | Result + expected persisted/read state |
| MHP-0539-INVALID | Malformed fields, contradictory area units or missing required field | Typed INVALID_INPUT; no unintended persistence | Error ID + unchanged state |
| MHP-0539-DENIED | Guest / cross-account / unauthorized staff role | FORBIDDEN; no PII or side effects | 403 / resolver exception + audit evidence |
| MHP-0539-MISSING | Missing record, source rights or unavailable source | Typed NOT_FOUND / UNAVAILABLE; never invent a value | Null-safe UI state or explicit blocking reason |
| MHP-0539-RETRY | Duplicate submission or network retry | Stable idempotent result; no double charge/lead/listing | Database count or event log |
| MHP-0539-REGRESSION | Existing relevant fixture and approved contract | Earlier story behavior remains identical | CI + screenshot or schema comparison |

## Bound UI/API field checks
- `FILTERS-C01` Filter sections: value `filters.sections` → `searchFacetOptions` `searchFacetOptions`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `FILTERS-C02` Price range: value `filters.price` → `searchFacetOptions` `searchFacetOptions`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `FILTERS-C03` Area units: value `filters.areaUnit` → `searchFacetOptions` `searchFacetOptions`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `FILTERS-C04` Clear all: value `filters.clear` → `searchFacetOptions` `searchFacetOptions`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `FILTERS-F01` Property type: value `filters.propertyType` → `searchFacetOptions` `searchFacetOptions`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `FILTERS-F02` Location radius: value `filters.radius` → `searchFacetOptions` `searchFacetOptions`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `FILTERS-F03` Price min / max: value `filters.price` → `searchFacetOptions` `searchFacetOptions`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `FILTERS-F04` Area min / max: value `filters.area` → `searchFacetOptions` `searchFacetOptions`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `FILTERS-CTA` Primary Button: value `ui.primaryAction` → `applyFilters` `searchFacetOptions`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.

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
