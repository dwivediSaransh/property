# Contract for MHP-0579

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `inquiryStatus` (query)
- Variables / input: `inquiryId`
- Response root: `data.inquiryStatus`
- Backend: `InquiryQuery.Status`
- Role / entitlement: `buyer`
- CTA: `View property` → `withdrawInquiry` (mutation)
- URL: `/inquiries/:id`; mobile route `INQUIRYSTATUSScreen`
- Wireframes: `design/wireframes/desktop/INQUIRYSTATUS.svg` and `design/wireframes/mobile/INQUIRYSTATUS.svg`

## UI element binding checklist

- `INQUIRYSTATUS-C01` Status timeline → `inquiry.events[]` (QUERY_OUTPUT); `inquiryStatus`; buyer
- `INQUIRYSTATUS-C02` Privacy notice → `privacy.notice` (SERVER_DERIVED); `inquiryStatus`; buyer
- `INQUIRYSTATUS-C03` Withdraw → `inquiry.withdraw` (SERVER_DERIVED); `inquiryStatus`; buyer
- `INQUIRYSTATUS-F01` Inquiry ID → `inquiry.id` (QUERY_VARIABLE); `inquiryStatus`; buyer
- `INQUIRYSTATUS-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `withdrawInquiry`; buyer


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
