# Contract for MHP-0568

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `availablePlans` (query)
- Variables / input: `country,platform`
- Response root: `data.availablePlans`
- Backend: `BillingQuery.Plans`
- Role / entitlement: `public`
- CTA: `Choose a plan` → `beginPlatformCheckout` (mutation)
- URL: `/pricing`; mobile route `PAYWALLScreen`
- Wireframes: `design/wireframes/desktop/PAYWALL.svg` and `design/wireframes/mobile/PAYWALL.svg`

## UI element binding checklist

- `PAYWALL-C01` Plan cards → `plans.items[]` (QUERY_OUTPUT); `availablePlans`; public
- `PAYWALL-C02` Comparison → `plans.compare` (QUERY_OUTPUT); `availablePlans`; public
- `PAYWALL-C03` Billing disclaimer → `plans.billingPolicy` (QUERY_OUTPUT); `availablePlans`; public
- `PAYWALL-C04` Restore access → `entitlements.restore` (SERVER_DERIVED); `availablePlans`; public
- `PAYWALL-F01` Plan → `billing.planId` (QUERY_OUTPUT); `availablePlans`; public
- `PAYWALL-F02` Billing location → `billing.country` (QUERY_OUTPUT); `availablePlans`; public
- `PAYWALL-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `beginPlatformCheckout`; public


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
