# MHP-0284 — implementable pseudocode bridge

**Story:** Create native buyer search filters and map/list state  
**Domain:** LISTING  
**Observable required result:** SearchPage  
**Input contract:** Search(filters,bounds)

> Pseudocode is a reviewed **implementation plan**, not compilable or tested code. Verify repository signatures, migrations and real API names before adapting. All contract names are proposed until reconciled.

```text
function saveOrPublishListing(actor, input, action):
    authorizeOwnerOrMandatedAgent(actor, input.listingId)
    validatePropertyTypeFieldsAndLocation(input)
    validateAskingPriceAndUnits(input)
    // Property-document uploads are OPTIONAL; never a publication prerequisite.
    if action == "SAVE_DRAFT": return upsertVersionedDraft(input)
    moderation = checkListingContentFraudAndContactConsent(input)
    if moderation.blocked: return BLOCKED(moderation.reasonCodes)
    saveListing(status="PENDING_REVIEW", trustState="NOT_INDEPENDENTLY_ASSESSED")
    onApprovedPublication: enqueueSearchIndexUpdateWithOutboxAndRetry()
    return publicationStateWithReasons()
// Negative: unsupported land use, another seller editing listing, false VERIFIED claim.
```

## Translate to the actual stack
- **ASP.NET Core / Hot Chocolate:** resolver delegates to application service; `[Authorize]`/policy plus record-level access; `CancellationToken`; typed error/result; EF Core transaction for stateful mutations.
- **SQL Server / EF Core:** tenant/property identifier filters, parameterized predicates, explicit area units, unique constraints, data provenance, audited changes and migration rollback.
- **Next.js / React Native:** typed operation, controlled input and normalization, semantics and accessible errors, loading/empty/unavailable states, same result semantics on both clients.
- **Official records:** no unapproved scraping; no automated legal-certification claims; record source scope, as-of date and match confidence; seller uploads optional.

## Required story-specific assertions
- **Positive:** Match web results and unit conversions for same shared query. Implement only the declared file/contract plus its closest tests..
- **Negative:** : Offline/timeout shows cached public preview with stale label, never fabricated update. AC3: Private seller precision not cached or displayed. AC4: typed contract `Search(filters,bounds)->SearchPage` is checked against agreed GraphQL/REST/model and synthetic fixtures. AC5: MHP-0284-POS..MHP-0284-E2E cover nominal, invalid, authorization, retry/rol
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `apps/mobile/src/features/search/BuyerSearchScreen.tsx` (verify path in repo)
