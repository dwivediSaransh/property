# Contract for MHP-0580

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `helpArticles` (query)
- Variables / input: `topic`
- Response root: `data.helpArticles`
- Backend: `ContentQuery.Help`
- Role / entitlement: `public`
- CTA: `Contact support` → `createSupportCase` (mutation)
- URL: `/help`; mobile route `HELPScreen`
- Wireframes: `design/wireframes/desktop/HELP.svg` and `design/wireframes/mobile/HELP.svg`

## UI element binding checklist

- `HELP-C01` FAQ → `help.articles[]` (QUERY_OUTPUT); `helpArticles`; public
- `HELP-C02` Methods → `help.methods` (NAVIGATION); `helpArticles`; public
- `HELP-C03` Terms → `policy.accepted` (NAVIGATION); `helpArticles`; public
- `HELP-C04` Support tickets → `support.tickets` (SERVER_DERIVED); `helpArticles`; public
- `HELP-F01` Help topic → `help.topic` (QUERY_OUTPUT); `helpArticles`; public
- `HELP-F02` Support message → `support.message` (QUERY_VARIABLE); `helpArticles`; public
- `HELP-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `createSupportCase`; public


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
