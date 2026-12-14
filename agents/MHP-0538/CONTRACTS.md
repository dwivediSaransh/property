# Contract for MHP-0538

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `locationSuggestions` (query)
- Variables / input: `text,sessionToken,types`
- Response root: `data.locationSuggestions`
- Backend: `GeoQuery.Suggest`
- Role / entitlement: `public`
- CTA: `Use selected place` → `selectGeoSuggestion` (navigation)
- URL: `/search/suggestions`; mobile route `SEARCHSUGGESTScreen`
- Wireframes: `design/wireframes/desktop/SEARCHSUGGEST.svg` and `design/wireframes/mobile/SEARCHSUGGEST.svg`

## UI element binding checklist

- `SEARCHSUGGEST-C01` Autocomplete → `suggestions.items[]` (QUERY_OUTPUT); `locationSuggestions`; public
- `SEARCHSUGGEST-C02` Tabs → `search.tabs` (LOCAL_STATE); `locationSuggestions`; public
- `SEARCHSUGGEST-C03` Recent searches → `search.recent` (LOCAL_STATE); `locationSuggestions`; public
- `SEARCHSUGGEST-C04` Clear → `search.clear` (LOCAL_STATE); `locationSuggestions`; public
- `SEARCHSUGGEST-F01` Search by society / village / Survey → `search.term` (QUERY_VARIABLE); `locationSuggestions`; public
- `SEARCHSUGGEST-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `selectGeoSuggestion`; public


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
