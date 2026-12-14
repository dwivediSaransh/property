# MHP-0294 — implementable pseudocode bridge

**Story:** Create contact-to-visit-to-offer E2E fraud regression  
**Domain:** QUALITY  
**Observable required result:** Message->Visit->Offer->Cancel  
**Input contract:** Lead

> Pseudocode is a reviewed **implementation plan**, not compilable or tested code. Verify repository signatures, migrations and real API names before adapting. All contract names are proposed until reconciled.

```text
// Use synthetic fixtures only; test observed behavior, never set Done from a plan.
for scenario in ["valid","invalid","unauthorized","empty","unavailable","retry"]:
    prepareIsolatedFixture(scenario, noRealPersonalData=true)
    response = runStoryOperationThroughActualClientOrApi(scenario)
    assertStatusPayloadAndSideEffects(response, expectedFor(scenario))
    captureTestCommandCommitShaOutputAndScreenshotsIfUi()
if anyRequiredTestFailed or signoffMissing: return NO_GO(withBlockers())
return EVIDENCE_PACKET(verifiedResultsOnly=true)
```

## Translate to the actual stack
- **ASP.NET Core / Hot Chocolate:** resolver delegates to application service; `[Authorize]`/policy plus record-level access; `CancellationToken`; typed error/result; EF Core transaction for stateful mutations.
- **SQL Server / EF Core:** tenant/property identifier filters, parameterized predicates, explicit area units, unique constraints, data provenance, audited changes and migration rollback.
- **Next.js / React Native:** typed operation, controlled input and normalization, semantics and accessible errors, loading/empty/unavailable states, same result semantics on both clients.
- **Official records:** no unapproved scraping; no automated legal-certification claims; record source scope, as-of date and match confidence; seller uploads optional.

## Required story-specific assertions
- **Positive:** Validate buyer owner consent, status transitions, web/native parity and notifications. Implement only the declared file/contract plus its closest tests..
- **Negative:** : Duplicate leads, impersonated owner and expired offer handled safely. AC3: Cross-account data requests return denied without side effects. AC4: typed contract `Lead->Message->Visit->Offer->Cancel` is checked against agreed GraphQL/REST/model and synthetic fixtures. AC5: MHP-0294-POS..MHP-0294-E2E cover nominal, invalid, authorization, retry/rollb
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `tests/e2e/BuyerSellerConversion.spec.ts` (verify path in repo)
