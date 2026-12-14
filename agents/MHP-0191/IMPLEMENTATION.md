# Implementation instructions — MHP-0191

## 0. Stop/go snapshot (max 5 minutes)
Story: **Catalog registration-market data sources**. Entry gate `G04`; hard prerequisites `MHP-0007;MHP-0109`. Do not begin implementation until each predecessor is marked Done **with evidence**, gate is Approved and legal/source permissions are recorded. Inspect current branch, `git rev-parse HEAD`, real target path and nearest test project. No repository was inspected while creating this plan.

## 1. Single-file code contract (target max 25-30 minutes)
- **Planned location:** `docs/data/REGISTRATION_SOURCE_INVENTORY.md`. Adjacent unit test file should follow the actual repository naming convention; do not invent a project namespace.
- **Input:** `Existing bounded input for Catalog registration-market data sources (inspect repo and approved contract).`.
- **Output:** `Document IGR Index-II, ASR, direct deed and aggregate publication sources, districts, rights and official URLs`.
- **Required effect:** Document IGR Index-II, ASR, direct deed and aggregate publication sources, districts, rights and official URLs
- **Specific procedure:** Document IGR Index-II, ASR, direct deed and aggregate publication sources, districts, rights and official URLs.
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
AC1: Document IGR Index-II, ASR, direct deed and aggregate publication sources, districts, rights and official URLs. AC2: Any unconfirmed source marked Unlicensed/Unavailable, never Connected. AC3: unauthorized actor cannot access protected data or mutate a different tenant property. AC4: source/permission/coverage metadata is included when dependent on external data. AC5: focused positive, negative, authorization and offline/empty regressions reviewed.

## 3. Fixture/test cases (max 20 minutes)
- `MHP-0191-POS` — happy: check `Catalog registration-market data sources` and record observed status + evidence.
- `MHP-0191-NEG` — invalid data: check `Catalog registration-market data sources` and record observed status + evidence.
- `MHP-0191-AUTH` — cross-user RBAC: check `Catalog registration-market data sources` and record observed status + evidence.
- `MHP-0191-EMPTY` — replay/idempotency: check `Catalog registration-market data sources` and record observed status + evidence.
- `MHP-0191-PARITY` — integrated parity/latency: check `Catalog registration-market data sources` and record observed status + evidence.

For each: synthetic arrange values, action, expected return/status, DB side effects and evidence link. Run exactly the repository's test commands; report Not Run if unavailable. Include an expired licence or source-unavailable case for market/RoR/court modules. Include equivalent UI state parity when screens consume a GraphQL contract.

## 4. Review and rollback (5 minutes)
- Review role: Backend Engineer / Domain SME; owner/legal approval cannot be automated.
- **Rollback:** Revert planned change at docs/data/REGISTRATION_SOURCE_INVENTORY.md; preserve evidence..
- Hand off changed paths (NOT planned paths), tested SHA, command stdout, explicit failed tests, screenshot for UX, unresolved blocker IDs, reviewer decision, and next story.
- Status stays Not Started or Blocked if no implementation evidence.

## 5. Scope limits / blocked branch
Do not connect unapproved IGR/RERA/Mahabhumi/eCourts bulk APIs; do not scrape or bypass controls. Do not promise clean title or absence of litigation. If no source coverage, show Unavailable rather than zero. If a 55-minute box is exceeded, checkpoint and split follow-up issue.
