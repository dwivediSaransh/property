# MHP-0506 — bounded existing microtasks

**Story:** Create 49-screen responsive wireframe register and editable SVG assets  
**Parent epic:** EP-83  
**Dependencies:** MHP-0505  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-1011 — Implement scoped SCREENS artifact
- **Scope:** Read parent and update only approved paths; do not assume code exists.
- **Specific acceptance:** Task: scoped code change or test evidence; no unrelated refactor; capture failed case.
- **Hard prerequisites:** MHP-0506
- **Target paths (planned):** design/tokens/*; design/screens/*; design/wireframes/*; design/screen-specs/*
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-1012 — Add tests and QA evidence for SCREENS
- **Scope:** Read parent and update only approved paths; do not assume code exists.
- **Specific acceptance:** Task: scoped code change or test evidence; no unrelated refactor; capture failed case.
- **Hard prerequisites:** MHT-1011
- **Target paths (planned):** design/tokens/*; design/screens/*; design/wireframes/*; design/screen-specs/*
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
