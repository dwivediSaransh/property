# Contract for MHP-0567

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `localityMarketSummary` (query)
- Variables / input: `localityId,propertyClass,period`
- Response root: `data.localityMarketSummary`
- Backend: `MarketQuery.LocalitySummary`
- Role / entitlement: `premium`
- CTA: `Explore heat map` → `marketHeatmapTiles` (query)
- URL: `/insights/:geo`; mobile route `MARKETScreen`
- Wireframes: `design/wireframes/desktop/MARKET.svg` and `design/wireframes/mobile/MARKET.svg`

## UI element binding checklist

- `MARKET-C01` Date range → `filters.period` (QUERY_VARIABLE); `localityMarketSummary`; premium
- `MARKET-C02` Property segment → `filters.propertyClass` (QUERY_VARIABLE); `localityMarketSummary`; premium
- `MARKET-C03` Coverage map → `coverage.cells[]` (QUERY_OUTPUT); `localityMarketSummary`; premium
- `MARKET-C04` Download methodology → `methodology.url` (NAVIGATION); `localityMarketSummary`; premium
- `MARKET-F01` Locality → `filters.localityId` (SERVER_DERIVED); `localityMarketSummary`; premium
- `MARKET-F02` Date range → `filters.period` (QUERY_VARIABLE); `localityMarketSummary`; premium
- `MARKET-F03` Property class → `filters.propertyClass` (QUERY_VARIABLE); `localityMarketSummary`; premium
- `MARKET-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `marketHeatmapTiles`; premium


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
