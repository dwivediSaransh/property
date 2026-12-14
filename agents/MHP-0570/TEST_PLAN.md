# MHP-0570 — test plan

**No tests have been executed by this planning pass.** All fixtures are synthetic.

| ID | Arrange | Expected | Evidence |
|---|---|---|---|
| MHP-0570-HAPPY | Authorized actor valid fixture | No fake empty values; GraphQL response and typed UI state per screen contract | Result + expected persisted/read state |
| MHP-0570-INVALID | Malformed fields, contradictory area units or missing required field | Typed INVALID_INPUT; no unintended persistence | Error ID + unchanged state |
| MHP-0570-DENIED | Guest / cross-account / unauthorized staff role | FORBIDDEN; no PII or side effects | 403 / resolver exception + audit evidence |
| MHP-0570-MISSING | Missing record, source rights or unavailable source | Typed NOT_FOUND / UNAVAILABLE; never invent a value | Null-safe UI state or explicit blocking reason |
| MHP-0570-RETRY | Duplicate submission or network retry | Stable idempotent result; no double charge/lead/listing | Database count or event log |
| MHP-0570-REGRESSION | Existing relevant fixture and approved contract | Earlier story behavior remains identical | CI + screenshot or schema comparison |

## Bound UI/API field checks
- `SOCIETYCONFIG-C01` BHK chips: value `filters.bhk` → `societyConfigurationRates` `societyConfigurationRates`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `SOCIETYCONFIG-C02` Unit conversion: value `display.convertedArea` → `societyConfigurationRates` `societyConfigurationRates`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `SOCIETYCONFIG-C03` Confidence legend: value `statistics.confidence` → `societyConfigurationRates` `societyConfigurationRates`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `SOCIETYCONFIG-C04` Charts: value `statistics.series[]` → `societyConfigurationRates` `societyConfigurationRates`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `SOCIETYCONFIG-F01` 1 / 2 / 3 BHK: value `filters.bhk` → `societyConfigurationRates` `societyConfigurationRates`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `SOCIETYCONFIG-F02` Area type: value `filters.areaBasis` → `societyConfigurationRates` `societyConfigurationRates`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `SOCIETYCONFIG-F03` Building: value `filters.towerId` → `societyConfigurationRates` `societyConfigurationRates`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `SOCIETYCONFIG-CTA` Primary Button: value `ui.primaryAction` → `changeConfiguration` `societyConfigurationRates`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.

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
