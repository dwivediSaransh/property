# MHP-0350 — Automate metric and leakage regression matrix

- **Epic:** EP-61 — Premium data product verification and pilot go-live
- **Sprint:** S21 | **Release:** R1-Premium | **Priority:** P0
- **Status:** Not Started; **time budget:** 50 minutes (25 implementation + 25 tests/review)
- **Hard predecessors:** MHP-0349, MHP-0342, MHP-0345
- **Target path (proposed, not inspected in live repository):** `tests/integration/MarketPremiumRegressionTests.cs`
- **Data rights / external blocker:** Runtime application repo and CI
- **Source of truth:** `backlog/stories.csv` and `contracts/README.md`

## Required tests (not yet executed)

**PMI-044-POS — successful contract**
Given synthetic authorized input with a valid coverage status, when this story's feature runs, then all synthetic expected values match and permission denied cases pass.

**PMI-044-NEG — invalid/sparse input**
Given contradictory, low-volume or malformed data, when the feature runs, then different property type/area basis cannot silently aggregate.

**PMI-044-AUTH — permission/PII boundary**
Given an unauthorized actor or cross-account access, when the feature runs, then paid data cannot be obtained by bypassing client controls.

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
