# MHP-0213 — implementable pseudocode bridge

**Story:** Implement category-aware filter panel  
**Domain:** LISTING  
**Observable required result:** Show budget, plot area, BHK for flats, use/NA status for land, possession/commercial type  
**Input contract:** Existing bounded input for Implement category-aware filter panel (inspect repo and approved contract).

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
- **Positive:** Show budget, plot area, BHK for flats, use/NA status for land, possession/commercial type.
- **Negative:** : Land never requires BHK; incompatible chips clear with confirmation. AC3: unauthorized actor cannot access protected data or mutate a different tenant property. AC4: source/permission/coverage metadata is included when dependent on external data. AC5: focused positive, negative, authorization and offline/empty regressions reviewed.
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `apps/web/src/features/search/PropertyFilterPanel.tsx` (verify path in repo)
