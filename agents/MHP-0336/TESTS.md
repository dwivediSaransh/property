# MHP-0336 — Build report generation with immutable methodology version

- **Epic:** EP-58 — Property-level buyer and seller pricing guidance
- **Sprint:** S18 | **Release:** R1-Premium | **Priority:** P1
- **Status:** Not Started; **time budget:** 50 minutes (25 implementation + 25 tests/review)
- **Hard predecessors:** MHP-0332, MHP-0335, MHP-0312
- **Target path (proposed, not inspected in live repository):** `src/api/Features/Market/Reports/MarketReportExporter.cs`
- **Data rights / external blocker:** Redistribution rights for export
- **Source of truth:** `backlog/stories.csv` and `contracts/README.md`

## Required tests (not yet executed)

**PMI-030-POS — successful contract**
Given synthetic authorized input with a valid coverage status, when this story's feature runs, then report includes figures and capture date and user watermark.

**PMI-030-NEG — invalid/sparse input**
Given contradictory, low-volume or malformed data, when the feature runs, then expired rights and revoked purchase block new downloads.

**PMI-030-AUTH — permission/PII boundary**
Given an unauthorized actor or cross-account access, when the feature runs, then report owner only; rate limits and file lifetime verified.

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
