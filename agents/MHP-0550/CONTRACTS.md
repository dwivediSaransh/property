# Contract for MHP-0550

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `createBuyerInterest` (mutation)
- Variables / input: `localityId,landSize,budget,notificationConsent,expiresAt`
- Response root: `data.createBuyerInterest`
- Backend: `InterestMutation.Create`
- Role / entitlement: `buyer`
- CTA: `Register area interest` → `createBuyerInterest` (mutation)
- URL: `/wanted`; mobile route `WANTEDScreen`
- Wireframes: `design/wireframes/desktop/WANTED.svg` and `design/wireframes/mobile/WANTED.svg`

## UI element binding checklist

- `WANTED-C01` Area search → `interest.localityId` (MUTATION_INPUT); `createBuyerInterest`; buyer
- `WANTED-C02` Interest form → `interest.data` (MUTATION_INPUT); `createBuyerInterest`; buyer
- `WANTED-C03` Contact privacy → `interest.contactPrivacy` (MUTATION_INPUT); `createBuyerInterest`; buyer
- `WANTED-F01` Preferred locality → `interest.localityId` (MUTATION_INPUT); `createBuyerInterest`; buyer
- `WANTED-F02` Land size → `interest.area` (MUTATION_INPUT); `createBuyerInterest`; buyer
- `WANTED-F03` Budget range → `filters.budget` (MUTATION_INPUT); `createBuyerInterest`; buyer
- `WANTED-F04` Notification consent → `interest.notificationConsent` (MUTATION_INPUT); `createBuyerInterest`; buyer
- `WANTED-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `createBuyerInterest`; buyer


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
