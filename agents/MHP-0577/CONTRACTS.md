# Contract for MHP-0577

**Proposed only.** Do not silently rename fields. Update schema+web+mobile+tests in one reviewed PR if naming is reconciled.

## This screen's exact API flow

- Data operation: `requestOtp` (mutation)
- Variables / input: `destination,channel`
- Response root: `data.requestOtp`
- Backend: `AuthMutation.RequestOtp`
- Role / entitlement: `public`
- CTA: `Continue` → `verifyOtp` (mutation)
- URL: `/signin`; mobile route `SIGNINScreen`
- Wireframes: `design/wireframes/desktop/SIGNIN.svg` and `design/wireframes/mobile/SIGNIN.svg`

## UI element binding checklist

- `SIGNIN-C01` Phone/email → `auth.destination` (MUTATION_INPUT); `requestOtp`; public
- `SIGNIN-C02` OTP → `auth.otp` (MUTATION_INPUT); `requestOtp`; public
- `SIGNIN-C03` Terms → `policy.accepted` (NAVIGATION); `requestOtp`; public
- `SIGNIN-C04` Help → `navigation.help` (MUTATION_INPUT); `requestOtp`; public
- `SIGNIN-F01` Mobile or email → `auth.destination` (MUTATION_INPUT); `requestOtp`; public
- `SIGNIN-F02` One-time code → `auth.otp` (MUTATION_INPUT); `requestOtp`; public
- `SIGNIN-CTA` Primary Button → `ui.primaryAction` (USER_ACTION); `verifyOtp`; public


## Shared request/response principles
- GraphQL operation uses generated variable types. Never send secrets or a government-site session from the mobile app.
- Server owns authorization, data rights, validation and audit. UI renders server-derived evidence without upgrading uncertainty to a guarantee.
- Typed error normalization: `AUTH_REQUIRED`, `FORBIDDEN`, `VALIDATION_FAILED`, `CONFLICT`, `ENTITLEMENT_REQUIRED`, `DATA_UNAVAILABLE`, `SOURCE_RIGHTS_RESTRICTED`, `RATE_LIMITED`.
- Form validation must not replace server validation. Preserve draft input when offline, but never queue unsafe repeated submissions.
- Data resolution: `UI control → client variable/state → GraphQL operation → resolver → domain service/EF Core or authorized adapter → response DTO → screen rendering`.
