# MHP-0176 — implementable pseudocode bridge

**Story:** Create isolated integration test host  
**Domain:** QUALITY  
**Observable required result:** Test host provisions disposable database and auth fixtures  
**Input contract:** Existing bounded input for Create isolated integration test host (inspect repo and approved contract).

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
- **Positive:** Test host provisions disposable database and auth fixtures.
- **Negative:**  Given invalid or contradictory input, when the operation is attempted, then reject test pointing to production database | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `tests/Infrastructure/ApiTestHost.cs` (verify path in repo)
