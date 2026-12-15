# Contract for MHP-0575

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `localityCoverage` (query)
- Variables / input: `localityId,sourceType,period`
- Response root: `data.localityCoverage`
- Backend: `MarketQuery.Coverage`
- Role / entitlement: `public`
- CTA: `Read methodology` → `inspectSourceCoverage` (query)
- URL: `/insights/coverage`; mobile route `DATACOVERAGEScreen`
- Wireframes: `design/wireframes/desktop/DATACOVERAGE.svg` and `design/wireframes/mobile/DATACOVERAGE.svg`

## UI element binding checklist

- `DATACOVERAGE-C01` Coverage grid → `coverage.cells[]` (QUERY_OUTPUT); `localityCoverage`; public
- `DATACOVERAGE-C02` Suppressed-cells legend → `coverage.suppression` (QUERY_OUTPUT); `localityCoverage`; public
- `DATACOVERAGE-C03` As-of date → `coverage.asOf` (QUERY_OUTPUT); `localityCoverage`; public
- `DATACOVERAGE-F01` Location → `filters.localityId` (QUERY_VARIABLE); `localityCoverage`; public
- `DATACOVERAGE-F02` Source type → `filters.sourceType` (QUERY_VARIABLE); `localityCoverage`; public
- `DATACOVERAGE-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `inspectSourceCoverage`; public


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
