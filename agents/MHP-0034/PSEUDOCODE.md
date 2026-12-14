# MHP-0034 — implementable pseudocode bridge

**Story:** Save self-declared seller role without documentary gate  
**Domain:** IDENTITY_SECURITY  
**Observable required result:** Explicit NotAssessed/Unconfirmed status, source/coverage/reviewer/checkedAt when available; PII-safe public output.  
**Input contract:** Listing declarations and/or staff-obtained licensed/official evidence; no user-uploaded legal papers required.

> Pseudocode is a reviewed **implementation plan**, not compilable or tested code. Verify repository signatures, migrations and real API names before adapting. All contract names are proposed until reconciled.

```text
function handleAuthenticatedAction(request, principal):
    requireValidSessionOrOtpChallenge(principal)
    authorizeTenantRoleResource(principal, request.resourceId, request.action)
    validateRateLimitsAndReplayProtection(request)
    result = executeMinimumPrivilegeOperation(request)
    auditWithoutSecretsOrRawIdentityDocuments(principal, request, result)
    return roleSafeProjection(result)
// Tests: guest / other owner's object / expired session / duplicated OTP / bypassed UI.
```

## Translate to the actual stack
- **ASP.NET Core / Hot Chocolate:** resolver delegates to application service; `[Authorize]`/policy plus record-level access; `CancellationToken`; typed error/result; EF Core transaction for stateful mutations.
- **SQL Server / EF Core:** tenant/property identifier filters, parameterized predicates, explicit area units, unique constraints, data provenance, audited changes and migration rollback.
- **Next.js / React Native:** typed operation, controlled input and normalization, semantics and accessible errors, loading/empty/unavailable states, same result semantics on both clients.
- **Official records:** no unapproved scraping; no automated legal-certification claims; record source scope, as-of date and match confidence; seller uploads optional.

## Required story-specific assertions
- **Positive:** Seller role mutation accepts role, contact consent and authority declaration; server stores status Unverified pending independent staff check..
- **Negative:** Reject malformed/contradictory input, data gaps and unsupported states without side effects.
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `services/api/Modules/Seller/SaveSellerProfileMutation.cs` (verify path in repo)
