# MHP-0498 — implementable pseudocode bridge

**Story:** Automate desktop/mobile visual regression snapshots  
**Domain:** QUALITY  
**Observable required result:** Implemented, tested Playwright screenshot suite with explicit error/empty/loading states  
**Input contract:** Design tokens + screen inventory + existing GraphQL schema; never invent API response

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
- **Positive:** Playwright screenshot suite. Concrete UX behavior: 1440,1024,768,390,320 snapshots compare approved baselines. Legacy alignment: MHP-0221..
- **Negative:** Reject malformed/contradictory input, data gaps and unsupported states without side effects.
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `tests/visual/responsive.spec.ts` (verify path in repo)
