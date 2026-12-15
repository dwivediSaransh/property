# MHP-0317 — Deduplicate and confidence-tag transaction/property links

- **Epic:** EP-55 — Licensed registered-sale ingestion and quality
- **Sprint:** S15 | **Release:** R1-Premium | **Priority:** P0
- **Status:** Not Started; **time budget:** 50 minutes (25 implementation + 25 tests/review)
- **Hard predecessors:** MHP-0316, MHP-0313, MHP-0203
- **Target path (proposed, not inspected in live repository):** `src/api/Features/Market/Import/TransactionLinker.cs`
- **Data rights / external blocker:** Identity resolution owner
- **Source of truth:** `backlog/stories.csv` and `contracts/README.md`

## Required tests (not yet executed)

**PMI-011-POS — successful contract**
Given synthetic authorized input with a valid coverage status, when this story's feature runs, then same SRO/year/doc number collapses duplicate import.

**PMI-011-NEG — invalid/sparse input**
Given contradictory, low-volume or malformed data, when the feature runs, then ambiguous survey number in multiple villages stays unmatched.

**PMI-011-AUTH — permission/PII boundary**
Given an unauthorized actor or cross-account access, when the feature runs, then reviewer-only correction with immutable audit history.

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
