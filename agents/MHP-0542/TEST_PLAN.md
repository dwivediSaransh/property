# MHP-0542 — test plan

**No tests have been executed by this planning pass.** All fixtures are synthetic.

| ID | Arrange | Expected | Evidence |
|---|---|---|---|
| MHP-0542-HAPPY | Authorized actor valid fixture | No fake empty values; GraphQL response and typed UI state per screen contract | Result + expected persisted/read state |
| MHP-0542-INVALID | Malformed fields, contradictory area units or missing required field | Typed INVALID_INPUT; no unintended persistence | Error ID + unchanged state |
| MHP-0542-DENIED | Guest / cross-account / unauthorized staff role | FORBIDDEN; no PII or side effects | 403 / resolver exception + audit evidence |
| MHP-0542-MISSING | Missing record, source rights or unavailable source | Typed NOT_FOUND / UNAVAILABLE; never invent a value | Null-safe UI state or explicit blocking reason |
| MHP-0542-RETRY | Duplicate submission or network retry | Stable idempotent result; no double charge/lead/listing | Database count or event log |
| MHP-0542-REGRESSION | Existing relevant fixture and approved contract | Earlier story behavior remains identical | CI + screenshot or schema comparison |

## Bound UI/API field checks
- `MAPLAYERS-C01` Map style: value `map.style` → `mapLayerAvailability` `mapLayerAvailability`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `MAPLAYERS-C02` Layer toggles: value `map.layers` → `mapLayerAvailability` `mapLayerAvailability`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `MAPLAYERS-C03` Legend: value `map.legend` → `mapLayerAvailability` `mapLayerAvailability`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `MAPLAYERS-C04` Fallback: value `map.fallback` → `mapLayerAvailability` `mapLayerAvailability`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `MAPLAYERS-F01` Listing markers: value `map.listings` → `mapLayerAvailability` `mapLayerAvailability`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `MAPLAYERS-F02` Roads: value `map.roads` → `mapLayerAvailability` `mapLayerAvailability`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `MAPLAYERS-F03` Available boundaries: value `map.boundaries` → `mapLayerAvailability` `mapLayerAvailability`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `MAPLAYERS-CTA` Primary Button: value `ui.primaryAction` → `changeMapLayer` `mapLayerAvailability`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.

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
