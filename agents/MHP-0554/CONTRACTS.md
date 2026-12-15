# Contract for MHP-0554

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `sellerInquiries` (query)
- Variables / input: `listingId,status,cursor`
- Response root: `data.sellerInquiries`
- Backend: `InquiryQuery.SellerInbox`
- Role / entitlement: `seller`
- CTA: `Respond to inquiry` → `respondToInquiry` (mutation)
- URL: `/seller/inquiries`; mobile route `LEADSScreen`
- Wireframes: `design/wireframes/desktop/LEADS.svg` and `design/wireframes/mobile/LEADS.svg`

## UI element binding checklist

- `LEADS-C01` Inquiry cards → `inquiries.items[]` (QUERY_OUTPUT); `sellerInquiries`; seller
- `LEADS-C02` Contact decision → `inquiry.contactDecision` (QUERY_VARIABLE); `sellerInquiries`; seller
- `LEADS-C03` Spam report → `inquiry.reportAbuse` (SERVER_DERIVED); `sellerInquiries`; seller
- `LEADS-F01` Inquiry filter → `filters.inquiryStatus` (QUERY_VARIABLE); `sellerInquiries`; seller
- `LEADS-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `respondToInquiry`; seller


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
