# Contract for MHP-0559

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `publicEvidenceDetails` (query)
- Variables / input: `listingId,category`
- Response root: `data.publicEvidenceDetails`
- Backend: `ResearchQuery.PublicEvidence`
- Role / entitlement: `public`
- CTA: `Open source method` → `navigateToSources` (navigation)
- URL: `/research/:id/sources`; mobile route `EVIDENCEDETAILScreen`
- Wireframes: `design/wireframes/desktop/EVIDENCEDETAIL.svg` and `design/wireframes/mobile/EVIDENCEDETAIL.svg`

## UI element binding checklist

- `EVIDENCEDETAIL-C01` Document references → `evidence.references[]` (QUERY_OUTPUT); `publicEvidenceDetails`; public
- `EVIDENCEDETAIL-C02` Source names → `evidence.sources[]` (QUERY_OUTPUT); `publicEvidenceDetails`; public
- `EVIDENCEDETAIL-C03` Limitations → `research.limitations` (QUERY_OUTPUT); `publicEvidenceDetails`; public
- `EVIDENCEDETAIL-C04` Search dates → `evidence.searchedAt` (QUERY_OUTPUT); `publicEvidenceDetails`; public
- `EVIDENCEDETAIL-F01` Source filter → `evidence.sourceType` (QUERY_OUTPUT); `publicEvidenceDetails`; public
- `EVIDENCEDETAIL-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `navigateToSources`; public


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
