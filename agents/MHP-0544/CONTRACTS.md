# Contract for MHP-0544

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `setSellerRole` (mutation)
- Variables / input: `role,phone,consent`
- Response root: `data.setSellerRole`
- Backend: `SellerMutation.SetRole`
- Role / entitlement: `authenticated`
- CTA: `Continue to details` → `setSellerRole` (mutation)
- URL: `/sell/start`; mobile route `SELLERROLEScreen`
- Wireframes: `design/wireframes/desktop/SELLERROLE.svg` and `design/wireframes/mobile/SELLERROLE.svg`

## UI element binding checklist

- `SELLERROLE-C01` Role cards → `seller.role` (MUTATION_INPUT); `setSellerRole`; authenticated
- `SELLERROLE-C02` Authority declaration → `seller.selfDeclaration` (MUTATION_INPUT); `setSellerRole`; authenticated
- `SELLERROLE-C03` Consent → `consent.granted` (MUTATION_INPUT); `setSellerRole`; authenticated
- `SELLERROLE-F01` I am owner / agent / developer → `seller.role` (MUTATION_INPUT); `setSellerRole`; authenticated
- `SELLERROLE-F02` Contact phone → `seller.phone` (MUTATION_INPUT); `setSellerRole`; authenticated
- `SELLERROLE-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `setSellerRole`; authenticated


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
