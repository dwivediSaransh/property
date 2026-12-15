# MHP-0514 — bounded existing microtasks

**Story:** Define responsive visual regression suite and evidence capture  
**Parent epic:** EP-83  
**Dependencies:** MHP-0507;MHP-0513  
**Prerequisite status:** Not Verified; work cannot begin until approved.

## 1. MHT-1027 — Implement scoped TEST artifact
- **Scope:** Read parent and update only approved paths; do not assume code exists.
- **Specific acceptance:** Task: scoped code change or test evidence; no unrelated refactor; capture failed case.
- **Hard prerequisites:** MHP-0514
- **Target paths (planned):** design/tokens/*; design/screens/*; design/wireframes/*; design/screen-specs/*
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## 2. MHT-1028 — Add tests and QA evidence for TEST
- **Scope:** Read parent and update only approved paths; do not assume code exists.
- **Specific acceptance:** Task: scoped code change or test evidence; no unrelated refactor; capture failed case.
- **Hard prerequisites:** MHT-1027
- **Target paths (planned):** design/tokens/*; design/screens/*; design/wireframes/*; design/screen-specs/*
- **Proof before completion:** exact change summary, real command/result, commit SHA, review and rollback.
- **Stop:** if dependency has no evidence, required access is unavailable, or the task exceeds timebox, do not guess.

## Final story integration checkpoint
1. Check both child tasks are individually reviewed as Done, with code/test evidence when appropriate.
2. Re-run the story-level positive, invalid, access, missing-source, retry and regression tests.
3. Confirm API wire contract and client states, if applicable; confirm no false data-rights assumptions.
4. Fill `HANDOFF.json` with observed evidence; request reviewer approval. Until then status remains Not Started/Blocked.
