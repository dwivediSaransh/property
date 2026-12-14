# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0095

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Review UI compares declared location/area/role against official RoR facts gathered by trained researchers; unresolved name/area mismatches remain flagged.

**Latest acceptance:** Given record matched to parcel, when reviewed, then show source, date, basis and differences. Given unknown or contradictory record, then no positive title status. Seller is never prompted to provide 7/12.

**Latest hard dependencies:** MHP-0094

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Implementation instructions — MHP-0095

## 0. Stop/go snapshot (max 5 minutes)
Story: **Build RoR evidence comparison screen**. Entry gate `G04`; hard prerequisites `MHP-0094`. Do not begin implementation until each predecessor is marked Done **with evidence**, gate is Approved and legal/source permissions are recorded. Inspect current branch, `git rev-parse HEAD`, real target path and nearest test project. No repository was inspected while creating this plan.

## 1. Single-file code contract (target max 25-30 minutes)
- **Planned location:** `apps/web/src/features/verification/RoRComparison.tsx`. Adjacent unit test file should follow the actual repository naming convention; do not invent a project namespace.
- **Input:** `Existing bounded input for Build RoR evidence comparison screen (inspect repo and approved contract).`.
- **Output:** `Screen displays seller claim versus source-backed field and discrepancy`.
- **Required effect:** Screen displays seller claim versus source-backed field and discrepancy
- **Specific procedure:** Screen displays seller claim versus source-backed field and discrepancy.
- **Domain invariants:** property/parcel/listing/seller/evidence separate; no cross-account read or state changes; source/data rights verified; unknown remains unknown.

### Pseudocode to adapt to actual source
```text
function Execute(request, actor, context):
    require authorize(actor, request.scope)  // fail with typed FORBIDDEN; no side effects
    require validated(request)                // explicit INVALID_INPUT, never silent coercion
    require dependenciesSatisfied(context)   // gate, source licence or reviewer where needed
    current = loadRelevantState(request)     // typed projection; no private data to guest
    result = applyScopedRule(current, request)
    if result.hasConflict or result.unavailable: return typedSafeFailure(result.code)
    persistAtomicallyIfMutation(result)       // idempotent and audited where relevant
    return sanitizeForRole(result, actor)      // no raw attachments/party PII to guest
```

Replace generic function names with the actual domain types or UI components in the existing project. Do not paste generic pseudocode as functioning implementation.

## 2. Concrete acceptance criteria
AC1 Given a correctly authorized actor and valid prerequisites, when build ror evidence comparison screen is executed, then screen displays seller claim versus source-backed field and discrepancy | AC2 Given invalid or contradictory input, when the operation is attempted, then reject auto-marking a match as conclusive ownership | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in apps/web/src/features/verification/RoRComparison.tsx is covered by a focused passing positive, negative and access-control/review test with attached evidence; AC5 (marketplace regression): Compare owner names, shares, survey scope and mutation chronology; present mismatches without making a binary title-clear assertion. AC6-V3: Integration contract must be exercised against typed consumer or fake external source; assert unavailable and access-denied states on web/native as applicable. AC7-V3: no unapproved government feed or unsupported verified/title/litigation claim; record actual proof before Done.

## 3. Fixture/test cases (max 20 minutes)
- `T-MHP-0095-POS` — happy: check `Build RoR evidence comparison screen` and record observed status + evidence.
- `T-MHP-0095-NEG` — invalid data: check `Build RoR evidence comparison screen` and record observed status + evidence.
- `T-MHP-0095-AUTH` — cross-user RBAC: check `Build RoR evidence comparison screen` and record observed status + evidence.
- `REG-MHP-0095-EDGE` — replay/idempotency: check `Build RoR evidence comparison screen` and record observed status + evidence.
- `REG-MHP-0095-MOBILE` — integrated parity/latency: check `Build RoR evidence comparison screen` and record observed status + evidence.

For each: synthetic arrange values, action, expected return/status, DB side effects and evidence link. Run exactly the repository's test commands; report Not Run if unavailable. Include an expired licence or source-unavailable case for market/RoR/court modules. Include equivalent UI state parity when screens consume a GraphQL contract.

## 4. Review and rollback (5 minutes)
- Review role: Frontend Engineer; owner/legal approval cannot be automated.
- **Rollback:** Revert planned change at apps/web/src/features/verification/RoRComparison.tsx; preserve evidence..
- Hand off changed paths (NOT planned paths), tested SHA, command stdout, explicit failed tests, screenshot for UX, unresolved blocker IDs, reviewer decision, and next story.
- Status stays Not Started or Blocked if no implementation evidence.

## 5. Scope limits / blocked branch
Do not connect unapproved IGR/RERA/Mahabhumi/eCourts bulk APIs; do not scrape or bypass controls. Do not promise clean title or absence of litigation. If no source coverage, show Unavailable rather than zero. If a 55-minute box is exceeded, checkpoint and split follow-up issue.
