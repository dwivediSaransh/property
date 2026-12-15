# Implementation instructions — MHP-0062

## 0. Stop/go snapshot (max 5 minutes)
Story: **Implement indexed search query**. Entry gate `G05`; hard prerequisites `MHP-0061`. Do not begin implementation until each predecessor is marked Done **with evidence**, gate is Approved and legal/source permissions are recorded. Inspect current branch, `git rev-parse HEAD`, real target path and nearest test project. No repository was inspected while creating this plan.

## 1. Single-file code contract (target max 25-30 minutes)
- **Planned location:** `services/api/Modules/Discovery/SearchListings.cs`. Adjacent unit test file should follow the actual repository naming convention; do not invent a project namespace.
- **Input:** `Existing bounded input for Implement indexed search query (inspect repo and approved contract).`.
- **Output:** `Query returns only public Published listings with stable ordering`.
- **Required effect:** Query returns only public Published listings with stable ordering
- **Specific procedure:** Query returns only public Published listings with stable ordering.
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
AC1 Given a correctly authorized actor and valid prerequisites, when implement indexed search query is executed, then query returns only public Published listings with stable ordering | AC2 Given invalid or contradictory input, when the operation is attempted, then reject draft or suspended records in results | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in services/api/Modules/Discovery/SearchListings.cs is covered by a focused passing positive, negative and access-control/review test with attached evidence; AC5 (marketplace regression): Index published-only results with bounded result counts; test combined filters/sort across flats, commercial and agricultural/NA land. AC6-V3: Integration contract must be exercised against typed consumer or fake external source; assert unavailable and access-denied states on web/native as applicable. AC7-V3: no unapproved government feed or unsupported verified/title/litigation claim; record actual proof before Done.

## 3. Fixture/test cases (max 20 minutes)
- `T-MHP-0062-POS` — happy: check `Implement indexed search query` and record observed status + evidence.
- `T-MHP-0062-NEG` — invalid data: check `Implement indexed search query` and record observed status + evidence.
- `T-MHP-0062-AUTH` — cross-user RBAC: check `Implement indexed search query` and record observed status + evidence.
- `REG-MHP-0062-EDGE` — replay/idempotency: check `Implement indexed search query` and record observed status + evidence.
- `REG-MHP-0062-MOBILE` — integrated parity/latency: check `Implement indexed search query` and record observed status + evidence.

For each: synthetic arrange values, action, expected return/status, DB side effects and evidence link. Run exactly the repository's test commands; report Not Run if unavailable. Include an expired licence or source-unavailable case for market/RoR/court modules. Include equivalent UI state parity when screens consume a GraphQL contract.

## 4. Review and rollback (5 minutes)
- Review role: Backend Engineer; owner/legal approval cannot be automated.
- **Rollback:** Revert planned change at services/api/Modules/Discovery/SearchListings.cs; preserve evidence..
- Hand off changed paths (NOT planned paths), tested SHA, command stdout, explicit failed tests, screenshot for UX, unresolved blocker IDs, reviewer decision, and next story.
- Status stays Not Started or Blocked if no implementation evidence.

## 5. Scope limits / blocked branch
Do not connect unapproved IGR/RERA/Mahabhumi/eCourts bulk APIs; do not scrape or bypass controls. Do not promise clean title or absence of litigation. If no source coverage, show Unavailable rather than zero. If a 55-minute box is exceeded, checkpoint and split follow-up issue.
