# MHP-0353 — Run human legal/security/data-quality launch approvals

- **Epic:** EP-61 — Premium data product verification and pilot go-live
- **Sprint:** S21 | **Release:** R1-Premium | **Priority:** P0
- **Status:** Not Started; **time budget:** 50 minutes (25 implementation + 25 tests/review)
- **Hard predecessors:** MHP-0352, MHP-0350, MHP-0312
- **Target path (proposed, not inspected in live repository):** `governance/PREMIUM_GO_NO_GO.md`
- **Data rights / external blocker:** All G-PMI approvals
- **Source of truth:** `backlog/stories.csv` and `contracts/README.md`

## Required tests (not yet executed)

**PMI-047-POS — successful contract**
Given synthetic authorized input with a valid coverage status, when this story's feature runs, then all four mandatory gates signed before real money collection.

**PMI-047-NEG — invalid/sparse input**
Given contradictory, low-volume or malformed data, when the feature runs, then any missing approval blocks paid launch.

**PMI-047-AUTH — permission/PII boundary**
Given an unauthorized actor or cross-account access, when the feature runs, then no agent may self-approve legal/data-source gates.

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
