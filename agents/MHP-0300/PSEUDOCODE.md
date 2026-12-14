# MHP-0300 — implementable pseudocode bridge

**Story:** Run WCAG, Core Web Vitals and conversion regression  
**Domain:** QUALITY  
**Observable required result:** EvidenceLinks  
**Input contract:** BrowserMatrix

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
- **Positive:** Web mobile viewport checks, locale Marathi/English, SEO canonical and legal disclosure pass. Implement only the declared file/contract plus its closest tests..
- **Negative:** : Slow 3G, image failures, missing consent show usable fallback. AC3: No PII/unsafe index pages published. AC4: typed contract `BrowserMatrix->EvidenceLinks` is checked against agreed GraphQL/REST/model and synthetic fixtures. AC5: MHP-0300-POS..MHP-0300-E2E cover nominal, invalid, authorization, retry/rollback, and integrated path; evidence record
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `tests/e2e/LaunchUXQuality.spec.ts` (verify path in repo)
