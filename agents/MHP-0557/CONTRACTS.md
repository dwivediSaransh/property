# Contract for MHP-0557

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `viewerProfile` (query)
- Variables / input: `none`
- Response root: `data.viewerProfile`
- Backend: `AccountQuery.Viewer`
- Role / entitlement: `authenticated`
- CTA: `Save changes` → `updateProfile` (mutation)
- URL: `/account`; mobile route `PROFILEScreen`
- Wireframes: `design/wireframes/desktop/PROFILE.svg` and `design/wireframes/mobile/PROFILE.svg`

## UI element binding checklist

- `PROFILE-C01` Contact settings → `profile.contacts` (QUERY_VARIABLE); `viewerProfile`; authenticated
- `PROFILE-C02` Privacy → `profile.privacy` (SERVER_DERIVED); `viewerProfile`; authenticated
- `PROFILE-C03` Notification toggle → `profile.notifications` (SERVER_DERIVED); `viewerProfile`; authenticated
- `PROFILE-C04` Sign out → `auth.signOut` (NAVIGATION); `viewerProfile`; authenticated
- `PROFILE-F01` Display name → `profile.displayName` (QUERY_VARIABLE); `viewerProfile`; authenticated
- `PROFILE-F02` Mobile/email → `profile.contact` (QUERY_VARIABLE); `viewerProfile`; authenticated
- `PROFILE-F03` Communication consent → `profile.communicationConsent` (QUERY_VARIABLE); `viewerProfile`; authenticated
- `PROFILE-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `updateProfile`; authenticated


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
