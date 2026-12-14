# MHP-0507 — bounded existing microtasks

**Story:** Build offline screen explorer and consistent screen-to-screen previews  
**Parent epic:** EP-83  
**Dependencies:** MHP-0506  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-1013 — Implement scoped GALLERY artifact
- **Scope:** Read parent and update only approved paths; do not assume code exists.
- **Specific acceptance:** Task: scoped code change or test evidence; no unrelated refactor; capture failed case.
- **Hard prerequisites:** MHP-0507
- **Target paths (planned):** design/tokens/*; design/screens/*; design/wireframes/*; design/screen-specs/*
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-1014 — Add tests and QA evidence for GALLERY
- **Scope:** Read parent and update only approved paths; do not assume code exists.
- **Specific acceptance:** Task: scoped code change or test evidence; no unrelated refactor; capture failed case.
- **Hard prerequisites:** MHT-1013
- **Target paths (planned):** design/tokens/*; design/screens/*; design/wireframes/*; design/screen-specs/*
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
