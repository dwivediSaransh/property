# Scoped procedure

1. Verify hard predecessors are complete: MHP-0506;MHP-0514. Stop if missing.
2. Confirm actual repo branch, commit, component locations and current contracts; do not guess paths.
3. Apply approved palette roles (not hard-coded component colors).
4. Implement only AGENT per screen contracts, including loading/empty/error/disabled and native safe-area.
5. Add small unit/component/E2E tests; run snapshot comparison for 390x844, 768 and 1440x980.
6. Preserve seller zero-document flow and scoped verification terms.
7. Save screenshot/test logs and create review handoff. Never mark Done until reviewed.

Pseudocode: `assert prereqs_complete(); read(tokens,spec); build(component); handle(states); test(responsive,a11y,negative); capture_evidence()`

Rollback: revert only code changed in this story; retain original V5.2 sources for diff.
