# MHP-0543 — test plan

**No tests have been executed by this planning pass.** All fixtures are synthetic.

| ID | Arrange | Expected | Evidence |
|---|---|---|---|
| MHP-0543-HAPPY | Authorized actor valid fixture | No fake empty values; GraphQL response and typed UI state per screen contract | Result + expected persisted/read state |
| MHP-0543-INVALID | Malformed fields, contradictory area units or missing required field | Typed INVALID_INPUT; no unintended persistence | Error ID + unchanged state |
| MHP-0543-DENIED | Guest / cross-account / unauthorized staff role | FORBIDDEN; no PII or side effects | 403 / resolver exception + audit evidence |
| MHP-0543-MISSING | Missing record, source rights or unavailable source | Typed NOT_FOUND / UNAVAILABLE; never invent a value | Null-safe UI state or explicit blocking reason |
| MHP-0543-RETRY | Duplicate submission or network retry | Stable idempotent result; no double charge/lead/listing | Database count or event log |
| MHP-0543-REGRESSION | Existing relevant fixture and approved contract | Earlier story behavior remains identical | CI + screenshot or schema comparison |

## Bound UI/API field checks
- `BUYER-C01` Progress: value `step.current` → `updateBuyerPreferences` `updateBuyerPreferences`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `BUYER-C02` Location selector: value `buyer.localityIds` → `updateBuyerPreferences` `updateBuyerPreferences`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `BUYER-C03` Checkboxes: value `buyer.preferences[]` → `updateBuyerPreferences` `updateBuyerPreferences`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `BUYER-C04` Save: value `savedListing.state` → `updateBuyerPreferences` `updateBuyerPreferences`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `BUYER-F01` Property goal: value `buyer.goal` → `updateBuyerPreferences` `updateBuyerPreferences`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `BUYER-F02` Location: value `filters.localityId` → `updateBuyerPreferences` `updateBuyerPreferences`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `BUYER-F03` Budget min / max: value `buyer.budget` → `updateBuyerPreferences` `updateBuyerPreferences`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `BUYER-F04` Area range: value `filters.area` → `updateBuyerPreferences` `updateBuyerPreferences`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `BUYER-CTA` Primary Button: value `ui.primaryAction` → `updateBuyerPreferences` `updateBuyerPreferences`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.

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
