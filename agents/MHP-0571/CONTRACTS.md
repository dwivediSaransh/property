# Contract for MHP-0571

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `landComparables` (query)
- Variables / input: `parcelId,landUse,period,areaUnit`
- Response root: `data.landComparables`
- Backend: `MarketQuery.LandComparables`
- Role / entitlement: `premium`
- CTA: `View matching rules` → `changeComparableFilter` (query)
- URL: `/land/:id/comps`; mobile route `LANDCOMPSScreen`
- Wireframes: `design/wireframes/desktop/LANDCOMPS.svg` and `design/wireframes/mobile/LANDCOMPS.svg`

## UI element binding checklist

- `LANDCOMPS-C01` Land-use filter → `filters.landUse` (QUERY_VARIABLE); `landComparables`; premium
- `LANDCOMPS-C02` Unit picker → `filters.areaUnit` (QUERY_VARIABLE); `landComparables`; premium
- `LANDCOMPS-C03` Deal table → `comparables.items[]` (QUERY_OUTPUT); `landComparables`; premium
- `LANDCOMPS-C04` ASR link → `asr.link` (QUERY_OUTPUT); `landComparables`; premium
- `LANDCOMPS-F01` Land classification → `filters.landUse` (QUERY_VARIABLE); `landComparables`; premium
- `LANDCOMPS-F02` Area unit → `filters.areaUnit` (LOCAL_STATE); `landComparables`; premium
- `LANDCOMPS-F03` Sale period → `filters.period` (QUERY_VARIABLE); `landComparables`; premium
- `LANDCOMPS-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `changeComparableFilter`; premium


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
