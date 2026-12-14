# MHP-0550 — test plan

**No tests have been executed by this planning pass.** All fixtures are synthetic.

| ID | Arrange | Expected | Evidence |
|---|---|---|---|
| MHP-0550-HAPPY | Authorized actor valid fixture | No fake empty values; GraphQL response and typed UI state per screen contract | Result + expected persisted/read state |
| MHP-0550-INVALID | Malformed fields, contradictory area units or missing required field | Typed INVALID_INPUT; no unintended persistence | Error ID + unchanged state |
| MHP-0550-DENIED | Guest / cross-account / unauthorized staff role | FORBIDDEN; no PII or side effects | 403 / resolver exception + audit evidence |
| MHP-0550-MISSING | Missing record, source rights or unavailable source | Typed NOT_FOUND / UNAVAILABLE; never invent a value | Null-safe UI state or explicit blocking reason |
| MHP-0550-RETRY | Duplicate submission or network retry | Stable idempotent result; no double charge/lead/listing | Database count or event log |
| MHP-0550-REGRESSION | Existing relevant fixture and approved contract | Earlier story behavior remains identical | CI + screenshot or schema comparison |

## Bound UI/API field checks
- `WANTED-C01` Area search: value `interest.localityId` → `createBuyerInterest` `createBuyerInterest`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `WANTED-C02` Interest form: value `interest.data` → `createBuyerInterest` `createBuyerInterest`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `WANTED-C03` Contact privacy: value `interest.contactPrivacy` → `createBuyerInterest` `createBuyerInterest`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `WANTED-F01` Preferred locality: value `interest.localityId` → `createBuyerInterest` `createBuyerInterest`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `WANTED-F02` Land size: value `interest.area` → `createBuyerInterest` `createBuyerInterest`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `WANTED-F03` Budget range: value `filters.budget` → `createBuyerInterest` `createBuyerInterest`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `WANTED-F04` Notification consent: value `interest.notificationConsent` → `createBuyerInterest` `createBuyerInterest`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `WANTED-CTA` Primary Button: value `ui.primaryAction` → `createBuyerInterest` `createBuyerInterest`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.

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
