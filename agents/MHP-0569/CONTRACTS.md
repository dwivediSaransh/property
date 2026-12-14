# Contract for MHP-0569

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `societyRegisteredSales` (query)
- Variables / input: `societyId,bhk,period,areaBasis,cursor`
- Response root: `data.societyRegisteredSales`
- Backend: `MarketQuery.SocietySales`
- Role / entitlement: `premium`
- CTA: `Filter comparable sales` → `changeComparableFilter` (query)
- URL: `/society/:slug/sales`; mobile route `SOCIETYSALESScreen`
- Wireframes: `design/wireframes/desktop/SOCIETYSALES.svg` and `design/wireframes/mobile/SOCIETYSALES.svg`

## UI element binding checklist

- `SOCIETYSALES-C01` Transaction table → `sales.items[]` (QUERY_OUTPUT); `societyRegisteredSales`; premium
- `SOCIETYSALES-C02` Source date → `sales.asOf` (QUERY_OUTPUT); `societyRegisteredSales`; premium
- `SOCIETYSALES-C03` Area basis → `filters.areaBasis` (QUERY_VARIABLE); `societyRegisteredSales`; premium
- `SOCIETYSALES-C04` Sample suppression → `sales.suppressionReason` (QUERY_OUTPUT); `societyRegisteredSales`; premium
- `SOCIETYSALES-F01` BHK → `filters.bhk` (QUERY_VARIABLE); `societyRegisteredSales`; premium
- `SOCIETYSALES-F02` Period → `filters.period` (QUERY_VARIABLE); `societyRegisteredSales`; premium
- `SOCIETYSALES-F03` Area basis → `filters.areaBasis` (QUERY_VARIABLE); `societyRegisteredSales`; premium
- `SOCIETYSALES-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `changeComparableFilter`; premium


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
