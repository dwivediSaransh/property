# MHP-0303 — implementable pseudocode bridge

**Story:** Test database restore, outbox replay and operational rollback  
**Domain:** PERSISTENCE  
**Observable required result:** RestoreEvidence  
**Input contract:** RunDrill(pointInTime,environment)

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
- **Positive:** Demonstrate supported RPO/RTO and no duplicate leads after replay. Implement only the declared file/contract plus its closest tests..
- **Negative:** : Backup corruption and failed restore block launch. AC3: Drill against masked synthetic environment only. AC4: typed contract `RunDrill(pointInTime,environment)->RestoreEvidence` is checked against agreed GraphQL/REST/model and synthetic fixtures. AC5: MHP-0303-POS..MHP-0303-E2E cover nominal, invalid, authorization, retry/rollback, and integrated
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `infra/runbooks/restore-replay-drill.md` (verify path in repo)
