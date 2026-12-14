# Contract for MHP-0564

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `sourceAuditEvents` (query)
- Variables / input: `sourceId,from,to,cursor`
- Response root: `data.sourceAuditEvents`
- Backend: `StaffQuery.SourceAudit`
- Role / entitlement: `staff`
- CTA: `Inspect record` → `openAuditEvent` (navigation)
- URL: `/staff/audit`; mobile route `SOURCEAUDITScreen`
- Wireframes: `design/wireframes/desktop/SOURCEAUDIT.svg` and `design/wireframes/mobile/SOURCEAUDIT.svg`

## UI element binding checklist

- `SOURCEAUDIT-C01` Audit table → `audit.events[]` (QUERY_OUTPUT); `sourceAuditEvents`; staff
- `SOURCEAUDIT-C02` Access logs → `audit.accessEvents[]` (QUERY_OUTPUT); `sourceAuditEvents`; staff
- `SOURCEAUDIT-C03` Expiry alerts → `source.expiry` (QUERY_OUTPUT); `sourceAuditEvents`; staff
- `SOURCEAUDIT-C04` Source status → `source.status` (QUERY_OUTPUT); `sourceAuditEvents`; staff
- `SOURCEAUDIT-F01` Source → `filters.sourceId` (QUERY_VARIABLE); `sourceAuditEvents`; staff
- `SOURCEAUDIT-F02` Request date → `filters.date` (QUERY_VARIABLE); `sourceAuditEvents`; staff
- `SOURCEAUDIT-F03` Rights status → `source.rightsStatus` (QUERY_OUTPUT); `sourceAuditEvents`; staff
- `SOURCEAUDIT-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `openAuditEvent`; staff


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
