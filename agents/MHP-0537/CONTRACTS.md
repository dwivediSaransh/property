# Contract for MHP-0537

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `savedProperties` (query)
- Variables / input: `sort,cursor`
- Response root: `data.savedProperties`
- Backend: `BuyerQuery.SavedProperties`
- Role / entitlement: `buyer`
- CTA: `Create saved search` → `removeSavedProperty` (mutation)
- URL: `/saved`; mobile route `SAVEDScreen`
- Wireframes: `design/wireframes/desktop/SAVED.svg` and `design/wireframes/mobile/SAVED.svg`

## UI element binding checklist

- `SAVED-C01` Saved cards → `saved.items[]` (QUERY_OUTPUT); `savedProperties`; buyer
- `SAVED-C02` Alert toggle → `saved.alertEnabled` (QUERY_OUTPUT); `savedProperties`; buyer
- `SAVED-C03` Remove → `saved.removeId` (QUERY_OUTPUT); `savedProperties`; buyer
- `SAVED-C04` Sort → `filters.sort` (LOCAL_STATE); `savedProperties`; buyer
- `SAVED-F01` Location → `filters.localityId` (QUERY_VARIABLE); `savedProperties`; buyer
- `SAVED-F02` Alert frequency → `alerts.frequency` (SERVER_DERIVED); `savedProperties`; buyer
- `SAVED-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `removeSavedProperty`; buyer


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
