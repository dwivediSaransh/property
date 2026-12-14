# MHP-0242 — implementable pseudocode bridge

**Story:** Define typed property identity and key constraints  
**Domain:** PERSISTENCE  
**Observable required result:** ValidationResult  
**Input contract:** PropertyIdentity(kind,districtId,talukaId,villageId,surveyOrCts,subdivision)

> Pseudocode is a reviewed **implementation plan**, not compilable or tested code. Verify repository signatures, migrations and real API names before adapting. All contract names are proposed until reconciled.

```text
// Model-first EF Core / SQL Server change (target names must follow inspected repo).
class DomainEntity: Id, TenantOrScopeId, CreatedAt, UpdatedAt, RowVersion
function Up(migration):
    createOnlyRequiredTablesAndIndexes(migration)
    addUniqueConstraintForNaturalOrExternalKeyWhenApproved()
    addForeignKeysWithoutCascadeLoss()
    preserveExistingRowsAndCompatibleReaders()
function Down(migration):
    removeNewObjectsWithoutDroppingPreexistingUserData()
test(): applyToEmptyDb(); applyToRealisticOldSchemaCopy(); ensureNoDataLoss()
// Separate property, parcel, listing, seller, deed evidence and price observations.
```

## Translate to the actual stack
- **ASP.NET Core / Hot Chocolate:** resolver delegates to application service; `[Authorize]`/policy plus record-level access; `CancellationToken`; typed error/result; EF Core transaction for stateful mutations.
- **SQL Server / EF Core:** tenant/property identifier filters, parameterized predicates, explicit area units, unique constraints, data provenance, audited changes and migration rollback.
- **Next.js / React Native:** typed operation, controlled input and normalization, semantics and accessible errors, loading/empty/unavailable states, same result semantics on both clients.
- **Official records:** no unapproved scraping; no automated legal-certification claims; record source scope, as-of date and match confidence; seller uploads optional.

## Required story-specific assertions
- **Positive:** Keep Property, Parcel, Listing, Seller and Evidence IDs separate with unambiguous unique keys. Implement only the declared file/contract plus its closest tests..
- **Negative:** : Empty village and conflicting CTS or Gat identity is invalid. AC3: Only owners of listing may link their property identity. AC4: typed contract `PropertyIdentity(kind,districtId,talukaId,villageId,surveyOrCts,subdivision)->ValidationResult` is checked against agreed GraphQL/REST/model and synthetic fixtures. AC5: MHP-0242-POS..MHP-0242-E2E cover 
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `services/api/Domain/Properties/PropertyIdentity.cs` (verify path in repo)
