# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0289

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Contact allowed for moderated, opted-in sellers even if platform research pending. Do not imply contact is proof of ownership.

**Latest acceptance:** Given research pending, contact allowed under seller consent; UI shows Not independently assessed. Given revoked consent or suspended listing, contact is blocked.

**Latest hard dependencies:** MHP-0077;MHP-0083;MHP-0239;MHP-0427

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Implementation instructions — MHP-0289

## 0. Stop/go snapshot (max 5 minutes)
Story: **Enforce contact eligibility and seller privacy at resolver**. Entry gate `G08`; hard prerequisites `MHP-0077;MHP-0083;MHP-0239`. Do not begin implementation until each predecessor is marked Done **with evidence**, gate is Approved and legal/source permissions are recorded. Inspect current branch, `git rev-parse HEAD`, real target path and nearest test project. No repository was inspected while creating this plan.

## 1. Single-file code contract (target max 25-30 minutes)
- **Planned location:** `services/api/Application/Leads/ContactEligibility.cs`. Adjacent unit test file should follow the actual repository naming convention; do not invent a project namespace.
- **Input:** `CanContact(viewerId,listingId,consent)`.
- **Output:** `Decision`.
- **Required effect:** Buyer can request contact only for approved active listing with lawful purpose. Implement only the declared file/contract plus its closest tests.
- **Specific procedure:** Evaluate ownership/contact quotas, anti-spam signals and lead status per request.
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
AC1: Buyer can request contact only for approved active listing with lawful purpose. AC2: Blocked, withdrawn or rate-limited requests do not reveal phone numbers. AC3: Owner masking, seller consent and abuse flags checked server side. AC4: typed contract `CanContact(viewerId,listingId,consent)->Decision` is checked against agreed GraphQL/REST/model and synthetic fixtures. AC5: MHP-0289-POS..MHP-0289-E2E cover nominal, invalid, authorization, retry/rollback, and integrated path; evidence recorded before Done. AC6: source rights/privacy/accuracy limits display Unavailable or Pending, never fabricated certainty.

## 3. Fixture/test cases (max 20 minutes)
- `MHP-0289-POS` — happy: check `Enforce contact eligibility and seller privacy at resolver` and record observed status + evidence.
- `MHP-0289-NEG` — invalid data: check `Enforce contact eligibility and seller privacy at resolver` and record observed status + evidence.
- `MHP-0289-AUTH` — cross-user RBAC: check `Enforce contact eligibility and seller privacy at resolver` and record observed status + evidence.
- `MHP-0289-REPLAY` — replay/idempotency: check `Enforce contact eligibility and seller privacy at resolver` and record observed status + evidence.
- `MHP-0289-E2E` — integrated parity/latency: check `Enforce contact eligibility and seller privacy at resolver` and record observed status + evidence.

For each: synthetic arrange values, action, expected return/status, DB side effects and evidence link. Run exactly the repository's test commands; report Not Run if unavailable. Include an expired licence or source-unavailable case for market/RoR/court modules. Include equivalent UI state parity when screens consume a GraphQL contract.

## 4. Review and rollback (5 minutes)
- Review role: Backend Engineer; owner/legal approval cannot be automated.
- **Rollback:** If regression, revert services/api/Application/Leads/ContactEligibility.cs or disable scoped feature flag; preserve safe data, do not delete evidence..
- Hand off changed paths (NOT planned paths), tested SHA, command stdout, explicit failed tests, screenshot for UX, unresolved blocker IDs, reviewer decision, and next story.
- Status stays Not Started or Blocked if no implementation evidence.

## 5. Scope limits / blocked branch
Do not connect unapproved IGR/RERA/Mahabhumi/eCourts bulk APIs; do not scrape or bypass controls. Do not promise clean title or absence of litigation. If no source coverage, show Unavailable rather than zero. If a 55-minute box is exceeded, checkpoint and split follow-up issue.
