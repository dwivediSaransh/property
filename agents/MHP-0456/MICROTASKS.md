# MHP-0456 — bounded existing microtasks

**Story:** Build data cards, badges, empty and loading states  
**Parent epic:** EP-76  
**Dependencies:** MHP-0455  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0911 — Build data cards, badges, empty and loading states — Implement scoped UX artifact and states
- **Scope:** Microtask 1/2: Implement scoped UX artifact and states. Output: Card, EvidenceBadge, Skeleton, Empty.
- **Specific acceptance:** Design contract and correct labels/states rendered; planned path reviewed
- **Hard prerequisites:** MHP-0455
- **Target paths (planned):** apps/web/src/components/ui/DataCards.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0912 — Build data cards, badges, empty and loading states — Write/execute focused tests + record handoff evidence
- **Scope:** Microtask 2/2: Write/execute focused tests + record handoff evidence. Output: Card, EvidenceBadge, Skeleton, Empty.
- **Specific acceptance:** Positive, negative, a11y and 320/390/1440 snapshots covered
- **Hard prerequisites:** MHT-0911
- **Target paths (planned):** apps/web/src/components/ui/DataCards.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
