# Contract for MHP-0581

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `createSupportCase` (mutation)
- Variables / input: `input,idempotencyKey`
- Response root: `data.createSupportCase`
- Backend: `SupportMutation.Create`
- Role / entitlement: `authenticated`
- CTA: `Submit support case` → `createSupportCase` (mutation)
- URL: `/support/new`; mobile route `SUPPORTCASEScreen`
- Wireframes: `design/wireframes/desktop/SUPPORTCASE.svg` and `design/wireframes/mobile/SUPPORTCASE.svg`

## UI element binding checklist

- `SUPPORTCASE-C01` Issue type → `support.category` (MUTATION_INPUT); `createSupportCase`; authenticated
- `SUPPORTCASE-C02` Record selector → `support.recordId` (MUTATION_INPUT); `createSupportCase`; authenticated
- `SUPPORTCASE-C03` Evidence option → `support.optionalEvidence` (MUTATION_INPUT); `createSupportCase`; authenticated
- `SUPPORTCASE-C04` Consent → `consent.granted` (MUTATION_INPUT); `createSupportCase`; authenticated
- `SUPPORTCASE-F01` Issue category → `support.category` (MUTATION_INPUT); `createSupportCase`; authenticated
- `SUPPORTCASE-F02` Listing / report ID → `support.subjectId` (MUTATION_INPUT); `createSupportCase`; authenticated
- `SUPPORTCASE-F03` Description → `listing.description` (MUTATION_INPUT); `createSupportCase`; authenticated
- `SUPPORTCASE-F04` Email / phone → `support.replyContact` (MUTATION_INPUT); `createSupportCase`; authenticated
- `SUPPORTCASE-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `createSupportCase`; authenticated


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
