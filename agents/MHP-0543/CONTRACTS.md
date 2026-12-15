# Contract for MHP-0543

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `updateBuyerPreferences` (mutation)
- Variables / input: `input`
- Response root: `data.updateBuyerPreferences`
- Backend: `BuyerMutation.UpdatePreferences`
- Role / entitlement: `authenticated`
- CTA: `Save preferences` → `updateBuyerPreferences` (mutation)
- URL: `/buyer/preferences`; mobile route `BUYERScreen`
- Wireframes: `design/wireframes/desktop/BUYER.svg` and `design/wireframes/mobile/BUYER.svg`

## UI element binding checklist

- `BUYER-C01` Progress → `step.current` (MUTATION_INPUT); `updateBuyerPreferences`; authenticated
- `BUYER-C02` Location selector → `buyer.localityIds` (MUTATION_INPUT); `updateBuyerPreferences`; authenticated
- `BUYER-C03` Checkboxes → `buyer.preferences[]` (MUTATION_INPUT); `updateBuyerPreferences`; authenticated
- `BUYER-C04` Save → `savedListing.state` (MUTATION_INPUT); `updateBuyerPreferences`; authenticated
- `BUYER-F01` Property goal → `buyer.goal` (MUTATION_INPUT); `updateBuyerPreferences`; authenticated
- `BUYER-F02` Location → `filters.localityId` (MUTATION_INPUT); `updateBuyerPreferences`; authenticated
- `BUYER-F03` Budget min / max → `buyer.budget` (MUTATION_INPUT); `updateBuyerPreferences`; authenticated
- `BUYER-F04` Area range → `filters.area` (MUTATION_INPUT); `updateBuyerPreferences`; authenticated
- `BUYER-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `updateBuyerPreferences`; authenticated


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
