# Contract for MHP-0555

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `buyerInterestDetails` (query)
- Variables / input: `interestId`
- Response root: `data.buyerInterestDetails`
- Backend: `InterestQuery.Details`
- Role / entitlement: `buyer`
- CTA: `Manage alert` → `withdrawBuyerInterest` (mutation)
- URL: `/wanted/confirmation`; mobile route `WANTEDCONFIRMScreen`
- Wireframes: `design/wireframes/desktop/WANTEDCONFIRM.svg` and `design/wireframes/mobile/WANTEDCONFIRM.svg`

## UI element binding checklist

- `WANTEDCONFIRM-C01` Consent summary → `interest.consent` (QUERY_VARIABLE); `buyerInterestDetails`; buyer
- `WANTEDCONFIRM-C02` Area map → `interest.areaGeometry` (QUERY_VARIABLE); `buyerInterestDetails`; buyer
- `WANTEDCONFIRM-C03` Expiration → `interest.expiresAt` (SERVER_DERIVED); `buyerInterestDetails`; buyer
- `WANTEDCONFIRM-C04` Opt-out → `alerts.optOut` (SERVER_DERIVED); `buyerInterestDetails`; buyer
- `WANTEDCONFIRM-F01` Alert radius → `interest.radius` (QUERY_VARIABLE); `buyerInterestDetails`; buyer
- `WANTEDCONFIRM-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `withdrawBuyerInterest`; buyer


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
