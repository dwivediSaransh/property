# V5.1 AUTHORITATIVE PRODUCT OVERRIDE — MHP-0121

V5.1 OVERRIDE: This is an INDEPENDENT RESEARCH workflow. Do not ask buyer/seller to upload 7/12, 8A, mutation, property card, sale deed, identity/title documents or litigation papers as a prerequisite. Staff obtain evidence from official sources through permitted human lookup, an approved licensed source, or a lawful office visit; field visits are optional when relevant and lawful. Seller provides a declaration and voluntarily opts in to contact only. Never infer ownership, title-clear or no-litigation from missing data.

**Latest scope:** Case: NotAssessed -> ResearchQueued -> RecordsInReview -> FieldVisitOptional -> ReviewerQA -> PublishedFindings -> Reopened. Field visit not required for all cases.

**Latest acceptance:** Given valid staff assignment and lawful source access, when case moves, then audit actor and evidence; field visit is optional. Given missing evidence, then Inconclusive, not Pass. Unauthorized transitions rejected.

**Latest hard dependencies:** MHP-0090;MHP-0095;MHP-0105;MHP-0110;MHP-0115;MHP-0120;MHP-0429;MHP-0430

Where older text below mentions mandatory seller/buyer ownership papers, seller-provided title evidence, mandatory document upload, or implied verified status, IGNORE it; follow this override and the V5.1 combined backlog. Staff/reviewer documentation may be uploaded internally only when permitted.

---

# Implementation instructions — MHP-0121

## 0. Stop/go snapshot (max 5 minutes)
Story: **Define verification case state machine**. Entry gate `G07`; hard prerequisites `MHP-0090;MHP-0095;MHP-0105;MHP-0110;MHP-0115;MHP-0120`. Do not begin implementation until each predecessor is marked Done **with evidence**, gate is Approved and legal/source permissions are recorded. Inspect current branch, `git rev-parse HEAD`, real target path and nearest test project. No repository was inspected while creating this plan.

## 1. Single-file code contract (target max 25-30 minutes)
- **Planned location:** `services/api/Modules/Verification/VerificationCaseState.cs`. Adjacent unit test file should follow the actual repository naming convention; do not invent a project namespace.
- **Input:** `Existing bounded input for Define verification case state machine (inspect repo and approved contract).`.
- **Output:** `Case transitions Intake, EvidencePending, UnderReview, QA, Closed and Reopened`.
- **Required effect:** Case transitions Intake, EvidencePending, UnderReview, QA, Closed and Reopened
- **Specific procedure:** Case transitions Intake, EvidencePending, UnderReview, QA, Closed and Reopened.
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
AC1 Given a correctly authorized actor and valid prerequisites, when define verification case state machine is executed, then case transitions Intake, EvidencePending, UnderReview, QA, Closed and Reopened | AC2 Given invalid or contradictory input, when the operation is attempted, then reject skipping QA on high-risk case | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | AC4 The output in services/api/Modules/Verification/VerificationCaseState.cs is covered by a focused passing positive, negative and access-control/review test with attached evidence; AC5 (marketplace regression): Evidence-review lifecycle separates unreviewed/matched/discrepant/unavailable; approvals require named reviewer.

## 3. Fixture/test cases (max 20 minutes)
- `T-MHP-0121-POS` — happy: check `Define verification case state machine` and record observed status + evidence.
- `T-MHP-0121-NEG` — invalid data: check `Define verification case state machine` and record observed status + evidence.
- `T-MHP-0121-AUTH` — cross-user RBAC: check `Define verification case state machine` and record observed status + evidence.
- `REG-MHP-0121-EDGE` — replay/idempotency: check `Define verification case state machine` and record observed status + evidence.
- `REG-MHP-0121-MOBILE` — integrated parity/latency: check `Define verification case state machine` and record observed status + evidence.

For each: synthetic arrange values, action, expected return/status, DB side effects and evidence link. Run exactly the repository's test commands; report Not Run if unavailable. Include an expired licence or source-unavailable case for market/RoR/court modules. Include equivalent UI state parity when screens consume a GraphQL contract.

## 4. Review and rollback (5 minutes)
- Review role: Backend Engineer; owner/legal approval cannot be automated.
- **Rollback:** Revert planned change at services/api/Modules/Verification/VerificationCaseState.cs; preserve evidence..
- Hand off changed paths (NOT planned paths), tested SHA, command stdout, explicit failed tests, screenshot for UX, unresolved blocker IDs, reviewer decision, and next story.
- Status stays Not Started or Blocked if no implementation evidence.

## 5. Scope limits / blocked branch
Do not connect unapproved IGR/RERA/Mahabhumi/eCourts bulk APIs; do not scrape or bypass controls. Do not promise clean title or absence of litigation. If no source coverage, show Unavailable rather than zero. If a 55-minute box is exceeded, checkpoint and split follow-up issue.
