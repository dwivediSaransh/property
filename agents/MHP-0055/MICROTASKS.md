# MHP-0055 — bounded existing microtasks

**Story:** Build listing media gallery UI  
**Parent epic:** EP-10  
**Dependencies:** MHP-0054  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-0109 — Implement build listing media gallery ui
- **Scope:** Gallery supports preview, remove and reorder state
- **Specific acceptance:** Implementation meets MHP-0055 AC1 and produces a reviewable diff at apps/web/src/features/listing/MediaGallery.tsx
- **Hard prerequisites:** MHP-0054
- **Target paths (planned):** apps/web/src/features/listing/MediaGallery.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-0110 — Test and document build listing media gallery ui
- **Scope:** Positive, negative, permission and failure-path checks are recorded against the planned artifact
- **Specific acceptance:** Tests T-MHP-0055-POS, T-MHP-0055-NEG and T-MHP-0055-AUTH pass, and review notes are attached
- **Hard prerequisites:** MHT-0109
- **Target paths (planned):** apps/web/src/features/listing/MediaGallery.tsx
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
