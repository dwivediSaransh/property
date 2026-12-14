# MHP-0475 — micro-implementation plan

Timebox: 50 minutes; split into two <=25 minute tasks. No broad refactor.

1. **Inspect** the legacy component/story `MHP-0380` and actual folder structure; report discrepancies from planned path. Never edit generated token source by hand without updating source JSON.
2. **Add or refine** the smallest component/screen at `apps/web/src/features/insights/SocietyPriceExplorer.tsx`, using design token aliases and existing shared primitives. Avoid copy-pasted controls.
3. **State** the typed inputs, visible outputs, loading, empty, error, disabled, permission-denied and offline behaviors from `CONTRACTS.md`. Connect to existing SDK only; otherwise stop at stubbed component fixture and mark integration blocked.
4. **Wire** event handling; enforce idempotency/consent where mutations occur. Ensure map/list parity, no-document seller policy, and record-source distinctions when relevant.
5. **Test** `UX-0475-P`, `-N`, `-A` using `TESTS.md`; take screenshots 1440, 390, 320; verify keyboard and accessible name/description.
6. **Hand off** exact changes, test logs, screenshots, known gaps, and rollback. If user flow needs new API or legal interpretation, create blocker and stop instead of fabricating behavior.

```text
load source tokens -> resolve semantic aliases -> render base component
if required data absent: show explicit unavailable state and safe fallback
if form invalid: show field error and focus summary; do not mutate
if submitted: disable duplicate action while awaiting existing API
if authorization denied: avoid showing protected fields and log safe event
```

**Rollback**: revert the scoped UI files and tests, retain existing screen fallback. No database migration is part of this story.
