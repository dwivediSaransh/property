# Implementation instructions — MHP-0212

## 0. Stop/go snapshot (max 5 minutes)
Story: **Implement three-locality search chips**. Entry gate `G08`; hard prerequisites `MHP-0211`. Do not begin implementation until each predecessor is marked Done **with evidence**, gate is Approved and legal/source permissions are recorded. Inspect current branch, `git rev-parse HEAD`, real target path and nearest test project. No repository was inspected while creating this plan.

## 1. Single-file code contract (target max 25-30 minutes)
- **Planned location:** `apps/web/src/features/search/LocationMultiSelect.tsx`. Adjacent unit test file should follow the actual repository naming convention; do not invent a project namespace.
- **Input:** `Existing bounded input for Implement three-locality search chips (inspect repo and approved contract).`.
- **Output:** `Select up to three district/locality/landmark chips with alias disambiguation`.
- **Required effect:** Select up to three district/locality/landmark chips with alias disambiguation
- **Specific procedure:** Select up to three district/locality/landmark chips with alias disambiguation.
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
AC1: Select up to three district/locality/landmark chips with alias disambiguation. AC2: Reject fourth selection, wrong district alias and duplicates without losing filters. AC3: unauthorized actor cannot access protected data or mutate a different tenant property. AC4: source/permission/coverage metadata is included when dependent on external data. AC5: focused positive, negative, authorization and offline/empty regressions reviewed.

## 3. Fixture/test cases (max 20 minutes)
- `MHP-0212-POS` — happy: check `Implement three-locality search chips` and record observed status + evidence.
- `MHP-0212-NEG` — invalid data: check `Implement three-locality search chips` and record observed status + evidence.
- `MHP-0212-AUTH` — cross-user RBAC: check `Implement three-locality search chips` and record observed status + evidence.
- `MHP-0212-EMPTY` — replay/idempotency: check `Implement three-locality search chips` and record observed status + evidence.
- `MHP-0212-PARITY` — integrated parity/latency: check `Implement three-locality search chips` and record observed status + evidence.

For each: synthetic arrange values, action, expected return/status, DB side effects and evidence link. Run exactly the repository's test commands; report Not Run if unavailable. Include an expired licence or source-unavailable case for market/RoR/court modules. Include equivalent UI state parity when screens consume a GraphQL contract.

## 4. Review and rollback (5 minutes)
- Review role: Frontend Engineer; owner/legal approval cannot be automated.
- **Rollback:** Revert planned change at apps/web/src/features/search/LocationMultiSelect.tsx; preserve evidence..
- Hand off changed paths (NOT planned paths), tested SHA, command stdout, explicit failed tests, screenshot for UX, unresolved blocker IDs, reviewer decision, and next story.
- Status stays Not Started or Blocked if no implementation evidence.

## 5. Scope limits / blocked branch
Do not connect unapproved IGR/RERA/Mahabhumi/eCourts bulk APIs; do not scrape or bypass controls. Do not promise clean title or absence of litigation. If no source coverage, show Unavailable rather than zero. If a 55-minute box is exceeded, checkpoint and split follow-up issue.
