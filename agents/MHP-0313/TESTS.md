# MHP-0313 — Create typed registered transaction storage

- **Epic:** EP-55 — Licensed registered-sale ingestion and quality
- **Sprint:** S15 | **Release:** R1-Premium | **Priority:** P0
- **Status:** Not Started; **time budget:** 50 minutes (25 implementation + 25 tests/review)
- **Hard predecessors:** MHP-0310, MHP-0196
- **Target path (proposed, not inspected in live repository):** `src/api/Infrastructure/Persistence/Migrations/AddMarketRecords.cs`
- **Data rights / external blocker:** Migration owner approval
- **Source of truth:** `backlog/stories.csv` and `contracts/README.md`

## Required tests (not yet executed)

**PMI-007-POS — successful contract**
Given synthetic authorized input with a valid coverage status, when this story's feature runs, then schema supports nullable consideration and multiple parcel refs.

**PMI-007-NEG — invalid/sparse input**
Given contradictory, low-volume or malformed data, when the feature runs, then negative consideration or future registration date rejected.

**PMI-007-AUTH — permission/PII boundary**
Given an unauthorized actor or cross-account access, when the feature runs, then raw doc metadata and identity restricted to service/reviewer roles.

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
