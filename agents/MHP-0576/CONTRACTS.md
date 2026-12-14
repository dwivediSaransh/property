# Contract for MHP-0576

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `publicMethodology` (query)
- Variables / input: `topic`
- Response root: `data.publicMethodology`
- Backend: `ContentQuery.Methodology`
- Role / entitlement: `public`
- CTA: `Explore sources` → `changeHelpTopic` (local)
- URL: `/methodology`; mobile route `METHODScreen`
- Wireframes: `design/wireframes/desktop/METHOD.svg` and `design/wireframes/mobile/METHOD.svg`

## UI element binding checklist

- `METHOD-C01` Definitions → `methodology.definitions` (QUERY_OUTPUT); `publicMethodology`; public
- `METHOD-C02` Method cards → `methodology.cards` (QUERY_OUTPUT); `publicMethodology`; public
- `METHOD-C03` Source rights → `methodology.sourceRights` (QUERY_OUTPUT); `publicMethodology`; public
- `METHOD-C04` FAQs → `help.articles[]` (QUERY_OUTPUT); `publicMethodology`; public
- `METHOD-F01` Topic → `filters.topic` (SERVER_DERIVED); `publicMethodology`; public
- `METHOD-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `changeHelpTopic`; public


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
