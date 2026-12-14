# MHP-0264 — implementable pseudocode bridge

**Story:** Add complete buyer web journey Playwright regression  
**Domain:** QUALITY  
**Observable required result:** Filter->Details->Save->Contact  
**Input contract:** SearchByThreeLocalities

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
- **Positive:** Visible price and units, filter counts, trust states and contact CTA work on desktop/tablet/mobile web. Implement only the declared file/contract plus its closest tests..
- **Negative:** : No results, expired source, invalid area, back/forward handled. AC3: Unauthenticated contact and different-owner data denied. AC4: typed contract `SearchByThreeLocalities->Filter->Details->Save->Contact` is checked against agreed GraphQL/REST/model and synthetic fixtures. AC5: MHP-0264-POS..MHP-0264-E2E cover nominal, invalid, authorization, retr
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `tests/e2e/BuyerSearchWeb.spec.ts` (verify path in repo)
