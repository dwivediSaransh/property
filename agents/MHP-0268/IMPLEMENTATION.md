# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0268

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Agent/developer self-declares mandate or representation role; internal staff checks authority via permitted sources or lawful direct confirmation. No deed or mandate file mandatory in app.

**Latest acceptance:** Given no uploaded mandate, form submits with authority=Unconfirmed. Given reviewer did not verify representation, do not show authorized badge. Given impersonation complaint, suspend and investigate.

**Latest hard dependencies:** MHP-0267;MHP-0439

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Implementation instructions — MHP-0268

## 0. Stop/go snapshot (max 5 minutes)
Story: **Add agent mandate and builder authorization capture**. Entry gate `G04`; hard prerequisites `MHP-0267`. Do not begin implementation until each predecessor is marked Done **with evidence**, gate is Approved and legal/source permissions are recorded. Inspect current branch, `git rev-parse HEAD`, real target path and nearest test project. No repository was inspected while creating this plan.

## 1. Single-file code contract (target max 25-30 minutes)
- **Planned location:** `services/api/Application/Sellers/MandateEvidenceHandler.cs`. Adjacent unit test file should follow the actual repository naming convention; do not invent a project namespace.
- **Input:** `SubmitMandate(sellerId,listingId,evidenceId,expiry)`.
- **Output:** `ReviewState`.
- **Required effect:** Agent/developer claims become PendingReview until evidence is checked. Implement only the declared file/contract plus its closest tests.
- **Specific procedure:** Vault reference and reviewer queue, never public raw file; record provenance.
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
AC1: Agent/developer claims become PendingReview until evidence is checked. AC2: Expired mandate or mismatched legal name rejects publish eligibility. AC3: No buyer receives mandate document URL publicly. AC4: typed contract `SubmitMandate(sellerId,listingId,evidenceId,expiry)->ReviewState` is checked against agreed GraphQL/REST/model and synthetic fixtures. AC5: MHP-0268-POS..MHP-0268-E2E cover nominal, invalid, authorization, retry/rollback, and integrated path; evidence recorded before Done. AC6: source rights/privacy/accuracy limits display Unavailable or Pending, never fabricated certainty.

## 3. Fixture/test cases (max 20 minutes)
- `MHP-0268-POS` — happy: check `Add agent mandate and builder authorization capture` and record observed status + evidence.
- `MHP-0268-NEG` — invalid data: check `Add agent mandate and builder authorization capture` and record observed status + evidence.
- `MHP-0268-AUTH` — cross-user RBAC: check `Add agent mandate and builder authorization capture` and record observed status + evidence.
- `MHP-0268-REPLAY` — replay/idempotency: check `Add agent mandate and builder authorization capture` and record observed status + evidence.
- `MHP-0268-E2E` — integrated parity/latency: check `Add agent mandate and builder authorization capture` and record observed status + evidence.

For each: synthetic arrange values, action, expected return/status, DB side effects and evidence link. Run exactly the repository's test commands; report Not Run if unavailable. Include an expired licence or source-unavailable case for market/RoR/court modules. Include equivalent UI state parity when screens consume a GraphQL contract.

## 4. Review and rollback (5 minutes)
- Review role: Backend Engineer; owner/legal approval cannot be automated.
- **Rollback:** If regression, revert services/api/Application/Sellers/MandateEvidenceHandler.cs or disable scoped feature flag; preserve safe data, do not delete evidence..
- Hand off changed paths (NOT planned paths), tested SHA, command stdout, explicit failed tests, screenshot for UX, unresolved blocker IDs, reviewer decision, and next story.
- Status stays Not Started or Blocked if no implementation evidence.

## 5. Scope limits / blocked branch
Do not connect unapproved IGR/RERA/Mahabhumi/eCourts bulk APIs; do not scrape or bypass controls. Do not promise clean title or absence of litigation. If no source coverage, show Unavailable rather than zero. If a 55-minute box is exceeded, checkpoint and split follow-up issue.
