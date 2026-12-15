# MHP-0332 — Add parcel/property matching confidence and individual history states

- **Epic:** EP-58 — Property-level buyer and seller pricing guidance
- **Sprint:** S18 | **Release:** R1-Premium | **Priority:** P1
- **Status:** Not Started; **time budget:** 50 minutes (25 implementation + 25 tests/review)
- **Hard predecessors:** MHP-0331, MHP-0317, MHP-0255
- **Target path (proposed, not inspected in live repository):** `src/api/Features/Market/Reports/PropertyHistoryService.cs`
- **Data rights / external blocker:** Deed matching reviewer signoff
- **Source of truth:** `backlog/stories.csv` and `contracts/README.md`

## Required tests (not yet executed)

**PMI-026-POS — successful contract**
Given synthetic authorized input with a valid coverage status, when this story's feature runs, then known property match displays date and eligible consideration category.

**PMI-026-NEG — invalid/sparse input**
Given contradictory, low-volume or malformed data, when the feature runs, then ambiguous CTS or missing unit never claims this exact property sold.

**PMI-026-AUTH — permission/PII boundary**
Given an unauthorized actor or cross-account access, when the feature runs, then direct party names and private identifying source rows are withheld.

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
