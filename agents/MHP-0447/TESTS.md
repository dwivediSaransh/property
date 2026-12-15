# MHP-0447 — deterministic test obligations

All tests planned, NOT executed.

| Test ID | Fixture / action | Expected | Type |
|---|---|---|---|
| UX-0447-P | Allowed persona with complete synthetic data; complete action | All cards have labelled photo fallback and marker legend | Positive |
| UX-0447-N | Invalid data, permission denied or missing authorized source | No unsourced government logo or misleading survey-boundary imagery | Negative |
| UX-0447-A | Keyboard Tab / Shift+Tab, Enter/Space/Escape and screen reader labels | All controls accessible; focus visible and returned from overlay | Accessibility |
| UX-0447-R | 1440/1024/768/390/320, 200% zoom, long Marathi translation | No horizontal scroll, sticky overlays do not obstruct controls | Responsive |
| UX-0447-S | Slow source, offline, load failed | Defined loading/empty/error fallback, no invented metric or legal guarantee | Resilience |

**Fixtures:** fake societies/parcels and sale amounts must be clearly marked SYNTHETIC. No real owners or deed PII in screenshots. Upload snapshot diff and axe output; a passing structural validator is not UI test execution.

**DoD:** test evidence + reviewer approval + copy check + no outstanding P0 a11y or incorrect legal/source language.
