# MHP-0335 — Explain methodology, excluded deals and uncertainty

- **Epic:** EP-58 — Property-level buyer and seller pricing guidance
- **Sprint:** S18 | **Release:** R1-Premium | **Priority:** P1
- **Status:** Not Started; **time budget:** 50 minutes (25 implementation + 25 tests/review)
- **Hard predecessors:** MHP-0331, MHP-0333, MHP-0334
- **Target path (proposed, not inspected in live repository):** `src/web/features/premium/MetricExplainability.tsx`
- **Data rights / external blocker:** Compliance copy signoff
- **Source of truth:** `backlog/stories.csv` and `contracts/README.md`

## Required tests (not yet executed)

**PMI-029-POS — successful contract**
Given synthetic authorized input with a valid coverage status, when this story's feature runs, then buyer can inspect what was compared and why.

**PMI-029-NEG — invalid/sparse input**
Given contradictory, low-volume or malformed data, when the feature runs, then low n, old period and mixed area never show confidently precise number.

**PMI-029-AUTH — permission/PII boundary**
Given an unauthorized actor or cross-account access, when the feature runs, then no source-linked private names leaked via explanation.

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
