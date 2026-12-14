# Contract for MHP-0560

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `moderationQueue` (query)
- Variables / input: `status,assigneeId,cursor`
- Response root: `data.moderationQueue`
- Backend: `StaffQuery.ModerationQueue`
- Role / entitlement: `staff`
- CTA: `Open review task` → `reviewModerationDecision` (mutation)
- URL: `/staff/moderation`; mobile route `ADMINScreen`
- Wireframes: `design/wireframes/desktop/ADMIN.svg` and `design/wireframes/mobile/ADMIN.svg`

## UI element binding checklist

- `ADMIN-C01` Status filters → `filters.status` (QUERY_VARIABLE); `moderationQueue`; staff
- `ADMIN-C02` Table → `items[]` (QUERY_OUTPUT); `moderationQueue`; staff
- `ADMIN-C03` Assignee → `staff.assigneeId` (SERVER_DERIVED); `moderationQueue`; staff
- `ADMIN-C04` Audit trail → `events[]` (QUERY_OUTPUT); `moderationQueue`; staff
- `ADMIN-F01` Queue status → `filters.status` (QUERY_VARIABLE); `moderationQueue`; staff
- `ADMIN-F02` Reviewer → `staff.reviewerId` (SERVER_DERIVED); `moderationQueue`; staff
- `ADMIN-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `reviewModerationDecision`; staff


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
