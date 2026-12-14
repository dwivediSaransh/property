# Contract for MHP-0546

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `saveListingDetails` (mutation)
- Variables / input: `listingId,input,version`
- Response root: `data.saveListingDetails`
- Backend: `ListingMutation.SaveDetails`
- Role / entitlement: `seller`
- CTA: `Continue to photos` → `saveListingDetails` (mutation)
- URL: `/sell/new/details`; mobile route `SELLDETAILScreen`
- Wireframes: `design/wireframes/desktop/SELLDETAIL.svg` and `design/wireframes/mobile/SELLDETAIL.svg`

## UI element binding checklist

- `SELLDETAIL-C01` Category fields → `listing.categoryFields` (MUTATION_INPUT); `saveListingDetails`; seller
- `SELLDETAIL-C02` Price input → `listing.askingPrice` (MUTATION_INPUT); `saveListingDetails`; seller
- `SELLDETAIL-C03` Area unit → `filters.areaUnit` (LOCAL_STATE); `saveListingDetails`; seller
- `SELLDETAIL-C04` Validation → `form.fieldErrors` (MUTATION_INPUT); `saveListingDetails`; seller
- `SELLDETAIL-F01` Asking price → `listing.askingPrice` (MUTATION_INPUT); `saveListingDetails`; seller
- `SELLDETAIL-F02` Size and unit → `listing.area` (MUTATION_INPUT); `saveListingDetails`; seller
- `SELLDETAIL-F03` Property use → `listing.permittedUseClaim` (MUTATION_INPUT); `saveListingDetails`; seller
- `SELLDETAIL-F04` Description → `listing.description` (MUTATION_INPUT); `saveListingDetails`; seller
- `SELLDETAIL-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `saveListingDetails`; seller


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
