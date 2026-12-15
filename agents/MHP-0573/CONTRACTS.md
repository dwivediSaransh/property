# Contract for MHP-0573

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `asrBenchmark` (query)
- Variables / input: `zoneId,fiscalYear,propertyClass,areaBasis`
- Response root: `data.asrBenchmark`
- Backend: `MarketQuery.Asr`
- Role / entitlement: `premium`
- CTA: `See valuation methods` → `changeAsrFilters` (query)
- URL: `/asr/:location`; mobile route `ASRDETAILScreen`
- Wireframes: `design/wireframes/desktop/ASRDETAIL.svg` and `design/wireframes/mobile/ASRDETAIL.svg`

## UI element binding checklist

- `ASRDETAIL-C01` Fiscal year → `asr.fiscalYear` (QUERY_OUTPUT); `asrBenchmark`; premium
- `ASRDETAIL-C02` Zone → `asr.zoneId` (QUERY_OUTPUT); `asrBenchmark`; premium
- `ASRDETAIL-C03` Property type → `filters.propertyType` (QUERY_VARIABLE); `asrBenchmark`; premium
- `ASRDETAIL-C04` Area basis → `filters.areaBasis` (QUERY_VARIABLE); `asrBenchmark`; premium
- `ASRDETAIL-F01` Financial year → `asr.fiscalYear` (QUERY_OUTPUT); `asrBenchmark`; premium
- `ASRDETAIL-F02` ASR zone → `asr.zoneId` (QUERY_OUTPUT); `asrBenchmark`; premium
- `ASRDETAIL-F03` Property class → `filters.propertyClass` (QUERY_VARIABLE); `asrBenchmark`; premium
- `ASRDETAIL-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `changeAsrFilters`; premium


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
