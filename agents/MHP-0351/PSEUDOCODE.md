# MHP-0351 — implementable pseudocode bridge

**Story:** Create coverage SLA, refresh and incident dashboard  
**Domain:** DEVOPS  
**Observable required result:** SloMonitor {freshness,completeness,licensed,queryLatency,tileErrorRate}  
**Input contract:** SloMonitor {freshness,completeness,licensed,queryLatency,tileErrorRate}

> Pseudocode is a reviewed **implementation plan**, not compilable or tested code. Verify repository signatures, migrations and real API names before adapting. All contract names are proposed until reconciled.

```text
function safelyRelease(change, environment):
    validateApprovedConfigurationNoSecretsInRepo(change)
    runLintBuildUnitContractAndSchemaCompatibilityTests()
    deployBehindFeatureFlagOrStagedEnvironment()
    observeHealthMetricsErrorRatesAndAuditEvents()
    if rollbackThresholdExceeded: disableFeatureFlag(); revertDeploymentSafely()
    recordArtifactShaAndHumanApproval()
// No production rollout, external credentials or approval assumed from planning.
```

## Translate to the actual stack
- **ASP.NET Core / Hot Chocolate:** resolver delegates to application service; `[Authorize]`/policy plus record-level access; `CancellationToken`; typed error/result; EF Core transaction for stateful mutations.
- **SQL Server / EF Core:** tenant/property identifier filters, parameterized predicates, explicit area units, unique constraints, data provenance, audited changes and migration rollback.
- **Next.js / React Native:** typed operation, controlled input and normalization, semantics and accessible errors, loading/empty/unavailable states, same result semantics on both clients.
- **Official records:** no unapproved scraping; no automated legal-certification claims; record source scope, as-of date and match confidence; seller uploads optional.

## Required story-specific assertions
- **Positive:** Monitor ingestion lag, SRO coverage, sample sufficiency, query errors and cache invalidation.
- **Negative:**  Given malformed, sparse or ineligible input, then expired license causes kill-switch with no paid values. | AC3 Given an unauthorized actor, then alerts go to approved operations roles only. | AC4 Synthetic deterministic tests prove outputs and edge cases with evidence; source and rights states are preserved.
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `docs/runbooks/MARKET_DATA_OPERATIONS.md` (verify path in repo)
