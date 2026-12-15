# Contract for MHP-0566

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `parcelIntelligence` (query)
- Variables / input: `parcelId,landUse,areaUnit,period`
- Response root: `data.parcelIntelligence`
- Backend: `LandQuery.ParcelIntelligence`
- Role / entitlement: `premium`
- CTA: `View parcel research` → `landComparables` (query)
- URL: `/land/:id`; mobile route `LANDScreen`
- Wireframes: `design/wireframes/desktop/LAND.svg` and `design/wireframes/mobile/LAND.svg`

## UI element binding checklist

- `LAND-C01` Parcel map → `parcel.geometry` (QUERY_OUTPUT); `parcelIntelligence`; premium
- `LAND-C02` ASR status → `parcel.asrCoverage` (QUERY_OUTPUT); `parcelIntelligence`; premium
- `LAND-C03` Land use → `filters.landUse` (QUERY_VARIABLE); `parcelIntelligence`; premium
- `LAND-C04` Comparable transactions → `comparables.items[]` (QUERY_OUTPUT); `parcelIntelligence`; premium
- `LAND-F01` Village / taluka → `filters.villageId` (SERVER_DERIVED); `parcelIntelligence`; premium
- `LAND-F02` Survey / Gat / CTS → `parcel.surveyIdentifier` (QUERY_OUTPUT); `parcelIntelligence`; premium
- `LAND-F03` Area / unit → `filters.area` (QUERY_VARIABLE); `parcelIntelligence`; premium
- `LAND-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `landComparables`; premium


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
