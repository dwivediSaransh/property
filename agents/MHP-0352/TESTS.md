# MHP-0352 — Plan limited Pune/PCMC eligible-locality pilot

- **Epic:** EP-61 — Premium data product verification and pilot go-live
- **Sprint:** S21 | **Release:** R1-Premium | **Priority:** P0
- **Status:** Not Started; **time budget:** 50 minutes (25 implementation + 25 tests/review)
- **Hard predecessors:** MHP-0351, MHP-0347, MHP-0339
- **Target path (proposed, not inspected in live repository):** `docs/release/PREMIUM_PILOT_PROTOCOL.md`
- **Data rights / external blocker:** Supply coverage and consent approvals
- **Source of truth:** `backlog/stories.csv` and `contracts/README.md`

## Required tests (not yet executed)

**PMI-046-POS — successful contract**
Given synthetic authorized input with a valid coverage status, when this story's feature runs, then eligible covered village available under flag after QA signoff.

**PMI-046-NEG — invalid/sparse input**
Given contradictory, low-volume or malformed data, when the feature runs, then unknown village never claims zero sales or triggers unfair billing.

**PMI-046-AUTH — permission/PII boundary**
Given an unauthorized actor or cross-account access, when the feature runs, then only release owner can activate pilot allowlist.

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
