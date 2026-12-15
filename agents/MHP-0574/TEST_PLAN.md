# MHP-0574 — test plan

**No tests have been executed by this planning pass.** All fixtures are synthetic.

| ID | Arrange | Expected | Evidence |
|---|---|---|---|
| MHP-0574-HAPPY | Authorized actor valid fixture | No fake empty values; GraphQL response and typed UI state per screen contract | Result + expected persisted/read state |
| MHP-0574-INVALID | Malformed fields, contradictory area units or missing required field | Typed INVALID_INPUT; no unintended persistence | Error ID + unchanged state |
| MHP-0574-DENIED | Guest / cross-account / unauthorized staff role | FORBIDDEN; no PII or side effects | 403 / resolver exception + audit evidence |
| MHP-0574-MISSING | Missing record, source rights or unavailable source | Typed NOT_FOUND / UNAVAILABLE; never invent a value | Null-safe UI state or explicit blocking reason |
| MHP-0574-RETRY | Duplicate submission or network retry | Stable idempotent result; no double charge/lead/listing | Database count or event log |
| MHP-0574-REGRESSION | Existing relevant fixture and approved contract | Earlier story behavior remains identical | CI + screenshot or schema comparison |

## Bound UI/API field checks
- `BILLING-C01` Subscription status: value `billing.entitlement` → `myEntitlements` `myEntitlements`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `BILLING-C02` Invoices: value `billing.invoices[]` → `myEntitlements` `myEntitlements`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `BILLING-C03` Restore purchase: value `billing.restore` → `myEntitlements` `myEntitlements`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `BILLING-C04` Cancel: value `billing.cancel` → `myEntitlements` `myEntitlements`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `BILLING-F01` Plan: value `billing.planId` → `myEntitlements` `myEntitlements`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `BILLING-F02` Payment history: value `billing.payments[]` → `myEntitlements` `myEntitlements`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `BILLING-CTA` Primary Button: value `ui.primaryAction` → `restorePlatformPurchase` `myEntitlements`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.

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
