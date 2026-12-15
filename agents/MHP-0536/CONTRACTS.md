# Contract for MHP-0536

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `listingDetails` (query)
- Variables / input: `listingId`
- Response root: `data.listingDetails`
- Backend: `ListingQuery.Details`
- Role / entitlement: `public`
- CTA: `Contact seller` → `createInquiry` (mutation)
- URL: `/properties/:slug`; mobile route `DETAILScreen`
- Wireframes: `design/wireframes/desktop/DETAIL.svg` and `design/wireframes/mobile/DETAIL.svg`

## UI element binding checklist

- `DETAIL-C01` Photo gallery → `listing.media[]` (QUERY_OUTPUT); `listingDetails`; public
- `DETAIL-C02` Save → `savedListing.state` (SERVER_DERIVED); `listingDetails`; public
- `DETAIL-C03` Evidence summary → `listing.researchSummary` (SERVER_DERIVED); `listingDetails`; public
- `DETAIL-C04` Inquiry card → `listing.inquiryEligibility` (QUERY_VARIABLE); `listingDetails`; public
- `DETAIL-F01` Contact preferences → `inquiry.contactPreference` (QUERY_VARIABLE); `listingDetails`; public
- `DETAIL-F02` Purpose of inquiry → `inquiry.reason` (QUERY_VARIABLE); `listingDetails`; public
- `DETAIL-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `createInquiry`; public


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
