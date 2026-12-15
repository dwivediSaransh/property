# Tests and acceptance for MHP-0520

Execution state: **NOT RUN — no application repo inspected.** Use synthetic fixtures before live data.

- `MHP-0520-OK`: valid inputs → correct typed query/mutation, response bound to documented controls; 390px mobile / 1440px web; proper token colors.
- `MHP-0520-INVALID`: malformed/blank input yields field-specific validation and no server side effects.
- `MHP-0520-DENIED`: not signed in / wrong seller / wrong assigned inspector / expired premium → server rejects regardless of client UI state.
- `MHP-0520-EMPTY`: no listings / no matched deeds / incomplete ASR / no source rights → explicit unavailable or suppression, not zero or invented price; no green title-clear badge.
- `MHP-0520-OFFLINE`: connection lost/timeout/429 → accessible error and safe retry; no duplicated mutation.
- `MHP-0520-ACCESSIBILITY`: field labels, error announcement, touch target >=44, focus, screen reader and mobile dynamic type.
- `MHP-0520-SECURITY`: logging excludes phone, OTP, document contents and Google keys; server owns auth/permissions.
- `MHP-0520-CONTRACT`: expected GraphQL operation, variable shape, authorization, response mapping and typed field paths match `FIELD_BINDINGS.csv`.

Capture screenshot, test command/output, trace ID and backend response redacted. No QA evidence recorded yet.
