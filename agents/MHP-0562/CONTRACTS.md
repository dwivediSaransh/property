# Contract for MHP-0562

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `inspectionAssignment` (query)
- Variables / input: `inspectionId`
- Response root: `data.inspectionAssignment`
- Backend: `StaffQuery.Inspection`
- Role / entitlement: `inspector`
- CTA: `Submit inspection` → `saveInspectionDraft` (mutation)
- URL: `/staff/visit/:id`; mobile route `FIELDScreen`
- Wireframes: `design/wireframes/desktop/FIELD.svg` and `design/wireframes/mobile/FIELD.svg`

## UI element binding checklist

- `FIELD-C01` Visit checklist → `inspection.checklist` (SERVER_DERIVED); `inspectionAssignment`; inspector
- `FIELD-C02` Geolocation consent → `inspection.locationConsent` (QUERY_VARIABLE); `inspectionAssignment`; inspector
- `FIELD-C03` Photos → `inspection.photos` (SERVER_DERIVED); `inspectionAssignment`; inspector
- `FIELD-C04` Supervisor handoff → `inspection.submit` (SERVER_DERIVED); `inspectionAssignment`; inspector
- `FIELD-F01` Visit status → `inspection.status` (QUERY_VARIABLE); `inspectionAssignment`; inspector
- `FIELD-F02` Access observed → `inspection.roadAccessObserved` (SERVER_DERIVED); `inspectionAssignment`; inspector
- `FIELD-F03` Physical condition → `inspection.condition` (SERVER_DERIVED); `inspectionAssignment`; inspector
- `FIELD-F04` Field notes → `inspection.notes` (QUERY_VARIABLE); `inspectionAssignment`; inspector
- `FIELD-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `saveInspectionDraft`; inspector


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
