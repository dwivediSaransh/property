# Contract for MHP-0549

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `myListings` (query)
- Variables / input: `status,cursor`
- Response root: `data.myListings`
- Backend: `ListingQuery.MyListings`
- Role / entitlement: `seller`
- CTA: `Create new listing` → `navigateToLeads` (navigation)
- URL: `/seller`; mobile route `SELLDASHScreen`
- Wireframes: `design/wireframes/desktop/SELLDASH.svg` and `design/wireframes/mobile/SELLDASH.svg`

## UI element binding checklist

- `SELLDASH-C01` Listing rows → `listings.items[]` (QUERY_OUTPUT); `myListings`; seller
- `SELLDASH-C02` Status filter → `filters.status` (QUERY_VARIABLE); `myListings`; seller
- `SELLDASH-C03` Edit → `listing.edit` (SERVER_DERIVED); `myListings`; seller
- `SELLDASH-C04` View leads → `inquiries.open` (NAVIGATION); `myListings`; seller
- `SELLDASH-F01` Listing status → `listing.status` (QUERY_VARIABLE); `myListings`; seller
- `SELLDASH-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `navigateToLeads`; seller


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
