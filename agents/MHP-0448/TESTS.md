# MHP-0448 — deterministic test obligations

All tests planned, NOT executed.

| Test ID | Fixture / action | Expected | Type |
|---|---|---|---|
| UX-0448-P | Allowed persona with complete synthetic data; complete action | Semantic values are consistent between browser and RN from token JSON | Positive |
| UX-0448-N | Invalid data, permission denied or missing authorized source | Fails CI on token drift or invalid CSS/color contrast | Negative |
| UX-0448-A | Keyboard Tab / Shift+Tab, Enter/Space/Escape and screen reader labels | All controls accessible; focus visible and returned from overlay | Accessibility |
| UX-0448-R | 1440/1024/768/390/320, 200% zoom, long Marathi translation | No horizontal scroll, sticky overlays do not obstruct controls | Responsive |
| UX-0448-S | Slow source, offline, load failed | Defined loading/empty/error fallback, no invented metric or legal guarantee | Resilience |

**Fixtures:** fake societies/parcels and sale amounts must be clearly marked SYNTHETIC. No real owners or deed PII in screenshots. Upload snapshot diff and axe output; a passing structural validator is not UI test execution.

**DoD:** test evidence + reviewer approval + copy check + no outstanding P0 a11y or incorrect legal/source language.
