# Contract for MHP-0556

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `savedSearchAlerts` (query)
- Variables / input: `cursor`
- Response root: `data.savedSearchAlerts`
- Backend: `BuyerQuery.SearchAlerts`
- Role / entitlement: `buyer`
- CTA: `Save alert` → `upsertSavedSearchAlert` (mutation)
- URL: `/alerts`; mobile route `ALERTSScreen`
- Wireframes: `design/wireframes/desktop/ALERTS.svg` and `design/wireframes/mobile/ALERTS.svg`

## UI element binding checklist

- `ALERTS-C01` Frequency → `alerts.frequency` (SERVER_DERIVED); `savedSearchAlerts`; buyer
- `ALERTS-C02` Channels → `alerts.channels` (SERVER_DERIVED); `savedSearchAlerts`; buyer
- `ALERTS-C03` Location → `filters.localityId` (QUERY_VARIABLE); `savedSearchAlerts`; buyer
- `ALERTS-C04` Opt-out → `alerts.optOut` (SERVER_DERIVED); `savedSearchAlerts`; buyer
- `ALERTS-F01` Saved search → `alerts.searchId` (QUERY_VARIABLE); `savedSearchAlerts`; buyer
- `ALERTS-F02` Daily / weekly → `alerts.frequency` (SERVER_DERIVED); `savedSearchAlerts`; buyer
- `ALERTS-F03` Email / push → `alerts.channels` (QUERY_VARIABLE); `savedSearchAlerts`; buyer
- `ALERTS-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `upsertSavedSearchAlert`; buyer


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
