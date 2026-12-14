# Contract for MHP-0578

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `createInquiry` (mutation)
- Variables / input: `listingId,reason,message,contactPreference,consent,idempotencyKey`
- Response root: `data.createInquiry`
- Backend: `InquiryMutation.Create`
- Role / entitlement: `buyer`
- CTA: `Send inquiry` → `createInquiry` (mutation)
- URL: `/inquiry/new`; mobile route `CONTACTScreen`
- Wireframes: `design/wireframes/desktop/CONTACT.svg` and `design/wireframes/mobile/CONTACT.svg`

## UI element binding checklist

- `CONTACT-C01` Reason selector → `inquiry.reason` (MUTATION_INPUT); `createInquiry`; buyer
- `CONTACT-C02` Phone preference → `inquiry.contactPreference` (MUTATION_INPUT); `createInquiry`; buyer
- `CONTACT-C03` Consent → `consent.granted` (MUTATION_INPUT); `createInquiry`; buyer
- `CONTACT-C04` Privacy note → `privacy.text` (MUTATION_INPUT); `createInquiry`; buyer
- `CONTACT-F01` Inquiry reason → `inquiry.reason` (MUTATION_INPUT); `createInquiry`; buyer
- `CONTACT-F02` Message → `inquiry.message` (MUTATION_INPUT); `createInquiry`; buyer
- `CONTACT-F03` Contact preference → `inquiry.contactPreference` (MUTATION_INPUT); `createInquiry`; buyer
- `CONTACT-F04` Consent → `consent.granted` (MUTATION_INPUT); `createInquiry`; buyer
- `CONTACT-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `createInquiry`; buyer


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
