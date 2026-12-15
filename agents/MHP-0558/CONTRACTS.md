# Contract for MHP-0558

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `publicResearchSummary` (query)
- Variables / input: `listingId`
- Response root: `data.publicResearchSummary`
- Backend: `ResearchQuery.PublicSummary`
- Role / entitlement: `public`
- CTA: `Read evidence scope` → `navigateToEvidence` (navigation)
- URL: `/research/:id`; mobile route `VERIFYScreen`
- Wireframes: `design/wireframes/desktop/VERIFY.svg` and `design/wireframes/mobile/VERIFY.svg`

## UI element binding checklist

- `VERIFY-C01` Source evidence → `research.sources[]` (QUERY_OUTPUT); `publicResearchSummary`; public
- `VERIFY-C02` Status labels → `research.checks[]` (QUERY_OUTPUT); `publicResearchSummary`; public
- `VERIFY-C03` Date stamps → `research.checkedAt` (QUERY_OUTPUT); `publicResearchSummary`; public
- `VERIFY-C04` Limitations → `research.limitations` (QUERY_OUTPUT); `publicResearchSummary`; public
- `VERIFY-F01` Evidence category → `research.category` (QUERY_OUTPUT); `publicResearchSummary`; public
- `VERIFY-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `navigateToEvidence`; public


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
