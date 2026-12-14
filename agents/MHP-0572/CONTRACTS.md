# Contract for MHP-0572

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `marketHeatmapTiles` (query)
- Variables / input: `viewport,metric,period,propertyClass,zoom`
- Response root: `data.marketHeatmapTiles`
- Backend: `MarketQuery.HeatmapTiles`
- Role / entitlement: `premium`
- CTA: `Adjust map layers` → `changeMetric` (query)
- URL: `/insights/heatmap`; mobile route `HEATMAPScreen`
- Wireframes: `design/wireframes/desktop/HEATMAP.svg` and `design/wireframes/mobile/HEATMAP.svg`

## UI element binding checklist

- `HEATMAP-C01` Geo grid → `heatmap.cells[]` (QUERY_OUTPUT); `marketHeatmapTiles`; premium
- `HEATMAP-C02` Metric selector → `heatmap.metric` (QUERY_OUTPUT); `marketHeatmapTiles`; premium
- `HEATMAP-C03` Legend → `map.legend` (QUERY_OUTPUT); `marketHeatmapTiles`; premium
- `HEATMAP-C04` Methodology → `methodology.url` (QUERY_OUTPUT); `marketHeatmapTiles`; premium
- `HEATMAP-F01` Period → `filters.period` (QUERY_VARIABLE); `marketHeatmapTiles`; premium
- `HEATMAP-F02` Area → `filters.area` (QUERY_VARIABLE); `marketHeatmapTiles`; premium
- `HEATMAP-F03` Property class → `filters.propertyClass` (QUERY_VARIABLE); `marketHeatmapTiles`; premium
- `HEATMAP-F04` Metric → `heatmap.metric` (QUERY_OUTPUT); `marketHeatmapTiles`; premium
- `HEATMAP-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `changeMetric`; premium


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
