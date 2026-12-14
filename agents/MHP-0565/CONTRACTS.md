# Contract for MHP-0565

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `societyPriceSummary` (query)
- Variables / input: `societyId,towerId,bhk,areaBasis,period`
- Response root: `data.societyPriceSummary`
- Backend: `MarketQuery.SocietySummary`
- Role / entitlement: `premium`
- CTA: `View registered comparables` → `societyRegisteredSales` (query)
- URL: `/society/:slug`; mobile route `SOCIETYScreen`
- Wireframes: `design/wireframes/desktop/SOCIETY.svg` and `design/wireframes/mobile/SOCIETY.svg`

## UI element binding checklist

- `SOCIETY-C01` BHK selector → `filters.bhk` (QUERY_VARIABLE); `societyPriceSummary`; premium
- `SOCIETY-C02` Area basis → `filters.areaBasis` (QUERY_VARIABLE); `societyPriceSummary`; premium
- `SOCIETY-C03` Price chart → `statistics.priceDistribution` (QUERY_OUTPUT); `societyPriceSummary`; premium
- `SOCIETY-C04` Source table → `statistics.provenance[]` (QUERY_OUTPUT); `societyPriceSummary`; premium
- `SOCIETY-F01` Society → `filters.societyId` (QUERY_VARIABLE); `societyPriceSummary`; premium
- `SOCIETY-F02` BHK → `filters.bhk` (QUERY_VARIABLE); `societyPriceSummary`; premium
- `SOCIETY-F03` Carpet area → `filters.carpetArea` (QUERY_VARIABLE); `societyPriceSummary`; premium
- `SOCIETY-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `societyRegisteredSales`; premium


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
