# Contract for MHP-0518

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## Foundational work

Add types for property cards, filters, drafts, research, premium coverage; clients generate types.

- Conform to `/contracts/graphql/schema_foundation.graphql`, `Screen_API_Contracts.csv`, `ERROR_AND_STATE_POLICY.md` and `UI_API_SECURITY_MATRIX.md`.
- Keep approved Evergreen/Ivory and Deep Ink/Sage theme tokens. Mobile cannot call SQL or official-record portals.


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
