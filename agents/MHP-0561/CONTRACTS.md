# Contract for MHP-0561

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `researchCase` (query)
- Variables / input: `caseId`
- Response root: `data.researchCase`
- Backend: `StaffQuery.ResearchCase`
- Role / entitlement: `staff`
- CTA: `Record findings` → `saveResearchCase` (mutation)
- URL: `/staff/research/:id`; mobile route `RESEARCHScreen`
- Wireframes: `design/wireframes/desktop/RESEARCH.svg` and `design/wireframes/mobile/RESEARCH.svg`

## UI element binding checklist

- `RESEARCH-C01` Source log → `research.sourceLog` (QUERY_OUTPUT); `researchCase`; staff
- `RESEARCH-C02` Match confidence → `research.matchConfidence` (QUERY_OUTPUT); `researchCase`; staff
- `RESEARCH-C03` Notes → `research.notes` (QUERY_OUTPUT); `researchCase`; staff
- `RESEARCH-C04` Two-person review → `research.secondReviewerId` (QUERY_OUTPUT); `researchCase`; staff
- `RESEARCH-F01` Record source → `research.sourceId` (QUERY_OUTPUT); `researchCase`; staff
- `RESEARCH-F02` Document reference → `research.documentReference` (QUERY_OUTPUT); `researchCase`; staff
- `RESEARCH-F03` Match basis → `research.matchBasis` (QUERY_OUTPUT); `researchCase`; staff
- `RESEARCH-F04` Search scope → `research.searchScope` (QUERY_OUTPUT); `researchCase`; staff
- `RESEARCH-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `saveResearchCase`; staff


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
