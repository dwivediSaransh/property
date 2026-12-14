# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0218

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Mobile parity with web: declared property data, optional photos, contact opt-in, resumable draft; no title/ID/deed upload gate.

**Latest acceptance:** Given permissions denied, when seller saves without photos/documents, then progress succeeds. Given offline save, when reconnected, then no auto-publication without explicit consent. No verified claim before staff review.

**Latest hard dependencies:** MHP-0217;MHP-0167;MHP-0439

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Implementation instructions — MHP-0218

## 0. Stop/go snapshot (max 5 minutes)
Story: **Implement mobile conditional seller wizard**. Entry gate `G08`; hard prerequisites `MHP-0217;MHP-0167`. Do not begin implementation until each predecessor is marked Done **with evidence**, gate is Approved and legal/source permissions are recorded. Inspect current branch, `git rev-parse HEAD`, real target path and nearest test project. No repository was inspected while creating this plan.

## 1. Single-file code contract (target max 25-30 minutes)
- **Planned location:** `apps/mobile/src/features/seller/SellerWizard.tsx`. Adjacent unit test file should follow the actual repository naming convention; do not invent a project namespace.
- **Input:** `Existing bounded input for Implement mobile conditional seller wizard (inspect repo and approved contract).`.
- **Output:** `Step and backend validation parity across land/flat/commercial, save drafts and upload`.
- **Required effect:** Step and backend validation parity across land/flat/commercial, save drafts and upload
- **Specific procedure:** Step and backend validation parity across land/flat/commercial, save drafts and upload.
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
AC1: Step and backend validation parity across land/flat/commercial, save drafts and upload. AC2: Denied camera/photo permission allows file picker or later upload. AC3: unauthorized actor cannot access protected data or mutate a different tenant property. AC4: source/permission/coverage metadata is included when dependent on external data. AC5: focused positive, negative, authorization and offline/empty regressions reviewed. AC6-V3: Integration contract must be exercised against typed consumer or fake external source; assert unavailable and access-denied states on web/native as applicable. AC7-V3: no unapproved government feed or unsupported verified/title/litigation claim; record actual proof before Done.

## 3. Fixture/test cases (max 20 minutes)
- `MHP-0218-POS` — happy: check `Implement mobile conditional seller wizard` and record observed status + evidence.
- `MHP-0218-NEG` — invalid data: check `Implement mobile conditional seller wizard` and record observed status + evidence.
- `MHP-0218-AUTH` — cross-user RBAC: check `Implement mobile conditional seller wizard` and record observed status + evidence.
- `MHP-0218-EMPTY` — replay/idempotency: check `Implement mobile conditional seller wizard` and record observed status + evidence.
- `MHP-0218-PARITY` — integrated parity/latency: check `Implement mobile conditional seller wizard` and record observed status + evidence.

For each: synthetic arrange values, action, expected return/status, DB side effects and evidence link. Run exactly the repository's test commands; report Not Run if unavailable. Include an expired licence or source-unavailable case for market/RoR/court modules. Include equivalent UI state parity when screens consume a GraphQL contract.

## 4. Review and rollback (5 minutes)
- Review role: Mobile Engineer; owner/legal approval cannot be automated.
- **Rollback:** Revert planned change at apps/mobile/src/features/seller/SellerWizard.tsx; preserve evidence..
- Hand off changed paths (NOT planned paths), tested SHA, command stdout, explicit failed tests, screenshot for UX, unresolved blocker IDs, reviewer decision, and next story.
- Status stays Not Started or Blocked if no implementation evidence.

## 5. Scope limits / blocked branch
Do not connect unapproved IGR/RERA/Mahabhumi/eCourts bulk APIs; do not scrape or bypass controls. Do not promise clean title or absence of litigation. If no source coverage, show Unavailable rather than zero. If a 55-minute box is exceeded, checkpoint and split follow-up issue.
