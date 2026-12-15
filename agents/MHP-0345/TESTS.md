# MHP-0345 — Enforce paywall at GraphQL/report/tiles API boundary

- **Epic:** EP-60 — Premium entitlement, billing and consumer trust
- **Sprint:** S20 | **Release:** R1-Premium | **Priority:** P1
- **Status:** Not Started; **time budget:** 50 minutes (25 implementation + 25 tests/review)
- **Hard predecessors:** MHP-0344, MHP-0330, MHP-0312
- **Target path (proposed, not inspected in live repository):** `src/api/Features/Market/Auth/MarketEntitlementPolicy.cs`
- **Data rights / external blocker:** Threat model review
- **Source of truth:** `backlog/stories.csv` and `contracts/README.md`

## Required tests (not yet executed)

**PMI-039-POS — successful contract**
Given synthetic authorized input with a valid coverage status, when this story's feature runs, then paid active account can read covered geography within limits.

**PMI-039-NEG — invalid/sparse input**
Given contradictory, low-volume or malformed data, when the feature runs, then guest/free, expired, refunded or source-blocked calls denied or unavailable.

**PMI-039-AUTH — permission/PII boundary**
Given an unauthorized actor or cross-account access, when the feature runs, then IDOR by account/report/geography is denied and audited.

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
