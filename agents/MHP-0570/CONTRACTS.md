# Contract for MHP-0570

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `societyConfigurationRates` (query)
- Variables / input: `societyId,towerId,bhk,areaBasis`
- Response root: `data.societyConfigurationRates`
- Backend: `MarketQuery.SocietyConfigurations`
- Role / entitlement: `premium`
- CTA: `Compare configurations` → `changeConfiguration` (query)
- URL: `/society/:slug/config`; mobile route `SOCIETYCONFIGScreen`
- Wireframes: `design/wireframes/desktop/SOCIETYCONFIG.svg` and `design/wireframes/mobile/SOCIETYCONFIG.svg`

## UI element binding checklist

- `SOCIETYCONFIG-C01` BHK chips → `filters.bhk` (LOCAL_STATE); `societyConfigurationRates`; premium
- `SOCIETYCONFIG-C02` Unit conversion → `display.convertedArea` (LOCAL_STATE); `societyConfigurationRates`; premium
- `SOCIETYCONFIG-C03` Confidence legend → `statistics.confidence` (QUERY_OUTPUT); `societyConfigurationRates`; premium
- `SOCIETYCONFIG-C04` Charts → `statistics.series[]` (QUERY_OUTPUT); `societyConfigurationRates`; premium
- `SOCIETYCONFIG-F01` 1 / 2 / 3 BHK → `filters.bhk` (QUERY_VARIABLE); `societyConfigurationRates`; premium
- `SOCIETYCONFIG-F02` Area type → `filters.areaBasis` (QUERY_VARIABLE); `societyConfigurationRates`; premium
- `SOCIETYCONFIG-F03` Building → `filters.towerId` (SERVER_DERIVED); `societyConfigurationRates`; premium
- `SOCIETYCONFIG-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `changeConfiguration`; premium


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
