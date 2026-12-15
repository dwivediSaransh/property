# MHP-0183 — implementable pseudocode bridge

**Story:** Generate synthetic demo listings  
**Domain:** PERSISTENCE  
**Observable required result:** Demo shows flat, land and commercial categories with clearly synthetic values  
**Input contract:** Existing bounded input for Generate synthetic demo listings (inspect repo and approved contract).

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
- **Positive:** Demo shows flat, land and commercial categories with clearly synthetic values.
- **Negative:**  Given invalid or contradictory input, when the operation is attempted, then reject live property marked synthetic without consent | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorize
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `database/seeds/pilot-demo-listings.json` (verify path in repo)
