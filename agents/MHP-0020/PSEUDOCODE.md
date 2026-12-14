# MHP-0020 — implementable pseudocode bridge

**Story:** Write deployment rollback playbook  
**Domain:** DEVOPS  
**Observable required result:** Playbook documents backup, migration compatibility and rollback signals  
**Input contract:** Existing bounded input for Write deployment rollback playbook (inspect repo and approved contract).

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
- **Positive:** Playbook documents backup, migration compatibility and rollback signals.
- **Negative:**  Given invalid or contradictory input, when the operation is attempted, then reject a release without rollback owner | AC3 Given an unauthenticated or non-owner actor, when they access or mutate the protected resource, then access is denied with no mutation or sensitive data leak; for governance documents require an explicit authorized reviewer | A
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `docs/operations/DEPLOYMENT_ROLLBACK.md` (verify path in repo)
