# Contract for MHP-0574

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `myEntitlements` (query)
- Variables / input: `none`
- Response root: `data.myEntitlements`
- Backend: `BillingQuery.Entitlements`
- Role / entitlement: `authenticated`
- CTA: `Manage plan` → `restorePlatformPurchase` (mutation)
- URL: `/account/billing`; mobile route `BILLINGScreen`
- Wireframes: `design/wireframes/desktop/BILLING.svg` and `design/wireframes/mobile/BILLING.svg`

## UI element binding checklist

- `BILLING-C01` Subscription status → `billing.entitlement` (QUERY_OUTPUT); `myEntitlements`; authenticated
- `BILLING-C02` Invoices → `billing.invoices[]` (QUERY_OUTPUT); `myEntitlements`; authenticated
- `BILLING-C03` Restore purchase → `billing.restore` (QUERY_OUTPUT); `myEntitlements`; authenticated
- `BILLING-C04` Cancel → `billing.cancel` (QUERY_OUTPUT); `myEntitlements`; authenticated
- `BILLING-F01` Plan → `billing.planId` (QUERY_OUTPUT); `myEntitlements`; authenticated
- `BILLING-F02` Payment history → `billing.payments[]` (QUERY_OUTPUT); `myEntitlements`; authenticated
- `BILLING-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `restorePlatformPurchase`; authenticated


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
