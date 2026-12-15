# Contract for MHP-0542

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `mapLayerAvailability` (query)
- Variables / input: `viewport,zoom`
- Response root: `data.mapLayerAvailability`
- Backend: `GeoQuery.Layers`
- Role / entitlement: `public`
- CTA: `Apply layers` → `changeMapLayer` (local)
- URL: `/map/layers`; mobile route `MAPLAYERSScreen`
- Wireframes: `design/wireframes/desktop/MAPLAYERS.svg` and `design/wireframes/mobile/MAPLAYERS.svg`

## UI element binding checklist

- `MAPLAYERS-C01` Map style → `map.style` (LOCAL_STATE); `mapLayerAvailability`; public
- `MAPLAYERS-C02` Layer toggles → `map.layers` (LOCAL_STATE); `mapLayerAvailability`; public
- `MAPLAYERS-C03` Legend → `map.legend` (QUERY_OUTPUT); `mapLayerAvailability`; public
- `MAPLAYERS-C04` Fallback → `map.fallback` (QUERY_OUTPUT); `mapLayerAvailability`; public
- `MAPLAYERS-F01` Listing markers → `map.listings` (LOCAL_STATE); `mapLayerAvailability`; public
- `MAPLAYERS-F02` Roads → `map.roads` (LOCAL_STATE); `mapLayerAvailability`; public
- `MAPLAYERS-F03` Available boundaries → `map.boundaries` (LOCAL_STATE); `mapLayerAvailability`; public
- `MAPLAYERS-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `changeMapLayer`; public


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
