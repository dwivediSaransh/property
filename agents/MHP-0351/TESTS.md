# MHP-0351 — Create coverage SLA, refresh and incident dashboard

- **Epic:** EP-61 — Premium data product verification and pilot go-live
- **Sprint:** S21 | **Release:** R1-Premium | **Priority:** P0
- **Status:** Not Started; **time budget:** 50 minutes (25 implementation + 25 tests/review)
- **Hard predecessors:** MHP-0318, MHP-0330, MHP-0348
- **Target path (proposed, not inspected in live repository):** `docs/runbooks/MARKET_DATA_OPERATIONS.md`
- **Data rights / external blocker:** Availability targets and on-call
- **Source of truth:** `backlog/stories.csv` and `contracts/README.md`

## Required tests (not yet executed)

**PMI-045-POS — successful contract**
Given synthetic authorized input with a valid coverage status, when this story's feature runs, then data lag triggers labeled stale banner and alert.

**PMI-045-NEG — invalid/sparse input**
Given contradictory, low-volume or malformed data, when the feature runs, then expired license causes kill-switch with no paid values.

**PMI-045-AUTH — permission/PII boundary**
Given an unauthorized actor or cross-account access, when the feature runs, then alerts go to approved operations roles only.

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
