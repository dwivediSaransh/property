# MHP-0322 — Rank nearby comparable registrations with size/date checks

- **Epic:** EP-56 — Registered-sale comparable and ASR metrics
- **Sprint:** S16 | **Release:** R1-Premium | **Priority:** P0
- **Status:** Not Started; **time budget:** 50 minutes (25 implementation + 25 tests/review)
- **Hard predecessors:** MHP-0321, MHP-0204
- **Target path (proposed, not inspected in live repository):** `src/api/Features/Market/Analytics/ComparableSelector.cs`
- **Data rights / external blocker:** Reviewer comparison policy
- **Source of truth:** `backlog/stories.csv` and `contracts/README.md`

## Required tests (not yet executed)

**PMI-016-POS — successful contract**
Given synthetic authorized input with a valid coverage status, when this story's feature runs, then flat comparisons prefer similar carpet basis and size.

**PMI-016-NEG — invalid/sparse input**
Given contradictory, low-volume or malformed data, when the feature runs, then rural NA and agricultural rates never pooled with flats or each other.

**PMI-016-AUTH — permission/PII boundary**
Given an unauthorized actor or cross-account access, when the feature runs, then public list excludes named parties and exact private unit identifiers.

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
