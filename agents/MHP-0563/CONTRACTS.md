# Contract for MHP-0563

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `inspectionAssignment` (query)
- Variables / input: `inspectionId`
- Response root: `data.inspectionAssignment`
- Backend: `StaffQuery.Inspection`
- Role / entitlement: `inspector`
- CTA: `Complete checklist` → `submitInspectionForReview` (mutation)
- URL: `/staff/visit/:id/checklist`; mobile route `INSPECTCHECKScreen`
- Wireframes: `design/wireframes/desktop/INSPECTCHECK.svg` and `design/wireframes/mobile/INSPECTCHECK.svg`

## UI element binding checklist

- `INSPECTCHECK-C01` Checklist → `inspection.checklist` (SERVER_DERIVED); `inspectionAssignment`; inspector
- `INSPECTCHECK-C02` Notes → `research.notes` (QUERY_OUTPUT); `inspectionAssignment`; inspector
- `INSPECTCHECK-C03` Photo evidence → `inspection.photos` (SERVER_DERIVED); `inspectionAssignment`; inspector
- `INSPECTCHECK-C04` Location consent → `inspection.locationConsent` (QUERY_VARIABLE); `inspectionAssignment`; inspector
- `INSPECTCHECK-F01` Site access → `inspection.siteAccess` (SERVER_DERIVED); `inspectionAssignment`; inspector
- `INSPECTCHECK-F02` Road frontage → `inspection.roadFrontage` (SERVER_DERIVED); `inspectionAssignment`; inspector
- `INSPECTCHECK-F03` Visible structures → `inspection.visibleStructures` (SERVER_DERIVED); `inspectionAssignment`; inspector
- `INSPECTCHECK-F04` Observed use → `inspection.observedUse` (SERVER_DERIVED); `inspectionAssignment`; inspector
- `INSPECTCHECK-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `submitInspectionForReview`; inspector


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
