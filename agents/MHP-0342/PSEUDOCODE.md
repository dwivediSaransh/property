# MHP-0342 — implementable pseudocode bridge

**Story:** Add web/native accessibility, performance and privacy checks  
**Domain:** IDENTITY_SECURITY  
**Observable required result:** UxCases {web,Android,iOS,keyboard,contrast,slowNetwork}  
**Input contract:** UxCases {web,Android,iOS,keyboard,contrast,slowNetwork}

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
- **Positive:** Regression suite for filters, legends, n-suppression, navigation and screen readers.
- **Negative:**  Given malformed, sparse or ineligible input, then zooming and query params cannot reveal suppressed cell data. | AC3 Given an unauthorized actor, then non-subscribers see locked states with no leaked payload. | AC4 Synthetic deterministic tests prove outputs and edge cases with evidence; source and rights states are preserved.
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `tests/e2e/premium-market-ux.spec.ts` (verify path in repo)
