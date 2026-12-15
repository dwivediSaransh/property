# MHP-0010 — implementable pseudocode bridge

**Story:** Record unresolved access decisions  
**Domain:** RIGHTS  
**Observable required result:** Unknown government API and scraping permissions stay Not Approved with owner  
**Input contract:** Existing bounded input for Record unresolved access decisions (inspect repo and approved contract).

> Pseudocode is a reviewed **implementation plan**, not compilable or tested code. Verify repository signatures, migrations and real API names before adapting. All contract names are proposed until reconciled.

```text
function decideSourceAccess(source, intendedUse, owner):
    evidence = loadWrittenTermsAndCurrentPermission(source)
    if missing(evidence) or not permits(evidence, intendedUse):
        return Decision(status="NOT_APPROVED", owner=owner, reason="MISSING_RIGHTS")
    recordApprovalVersionAndExpiry(evidence, reviewer=authorizedHuman)
    return Decision(status="APPROVED_FOR_SCOPED_USE", allowedActions=evidence.scopes)
// No bulk scrape / automated download / public redistribution without explicit approval.
// An unapproved data adapter returns UNAVAILABLE, not invented values.
```

## Translate to the actual stack
- **ASP.NET Core / Hot Chocolate:** resolver delegates to application service; `[Authorize]`/policy plus record-level access; `CancellationToken`; typed error/result; EF Core transaction for stateful mutations.
- **SQL Server / EF Core:** tenant/property identifier filters, parameterized predicates, explicit area units, unique constraints, data provenance, audited changes and migration rollback.
- **Next.js / React Native:** typed operation, controlled input and normalization, semantics and accessible errors, loading/empty/unavailable states, same result semantics on both clients.
- **Official records:** no unapproved scraping; no automated legal-certification claims; record source scope, as-of date and match confidence; seller uploads optional.

## Required story-specific assertions
- **Positive:** Unknown government API and scraping permissions stay Not Approved with owner.
- **Negative:**  Given invalid or contradictory input, when the operation is attempted, then reject undocumented automated scraping assumptions | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized r
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `docs/legal/DATA_ACCESS_DECISIONS.csv` (verify path in repo)
