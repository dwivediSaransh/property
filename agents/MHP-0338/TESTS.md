# MHP-0338 — Build multi-layer interactive heatmap on web

- **Epic:** EP-59 — Web and React Native premium market experience
- **Sprint:** S19 | **Release:** R1-Premium | **Priority:** P1
- **Status:** Not Started; **time budget:** 50 minutes (25 implementation + 25 tests/review)
- **Hard predecessors:** MHP-0337, MHP-0329, MHP-0328
- **Target path (proposed, not inspected in live repository):** `src/web/features/premium/MarketHeatmap.tsx`
- **Data rights / external blocker:** Map SDK/provider commercial terms
- **Source of truth:** `backlog/stories.csv` and `contracts/README.md`

## Required tests (not yet executed)

**PMI-032-POS — successful contract**
Given synthetic authorized input with a valid coverage status, when this story's feature runs, then toggle never changes denominator without indicating it.

**PMI-032-NEG — invalid/sparse input**
Given contradictory, low-volume or malformed data, when the feature runs, then zero and unknown cells have distinct treatments.

**PMI-032-AUTH — permission/PII boundary**
Given an unauthorized actor or cross-account access, when the feature runs, then no precise point pin or private party identity exposed.

## Follow-on regression matrix
- Distinguish sold consideration / ASR / asking price in every DTO and screen.
- Test distinct geography and land/house/flat types; no mixed carpet/land areas.
- Missing month, incomplete SRO, zero vs unavailable, late-arriving correction.
- Retry/idempotency and entitlement fail closed; no cached bypass after revocation.

## Test commands (adapt to actual repository)
```text
# Backend: dotnet test <solution-or-target-test-project> --filter FullyQualifiedName~Market
# Web: npm run test -- <matching-feature-path>
# Native: npm test -- <matching-feature-path>
# These are suggestions; do not report PASS without running real repo commands.
```

## Evidence template to fill after execution
- Actual files changed:
- Commit SHA / PR URL:
- Test command / runtime:
- Observed PASS / FAIL, exact test count:
- Reviewed by / date:
- Source rights / legal approval (if applicable):
- Known gaps / unresolved blockers:
- Rollback and verification:
