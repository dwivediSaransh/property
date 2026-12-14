# MHP-0302 — implementable pseudocode bridge

**Story:** Implement SLO dashboard and incident alert correlation  
**Domain:** DEVOPS  
**Observable required result:** Alerts  
**Input contract:** Measure(apiLatency,errorRate,searchLag,jobLag)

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
- **Positive:** Alert rules cover buyer search, GraphQL, uploads, search index, message and review jobs. Implement only the declared file/contract plus its closest tests..
- **Negative:** : No alert should expose owner/party data in label names. AC3: Only oncall role can acknowledge production alert. AC4: typed contract `Measure(apiLatency,errorRate,searchLag,jobLag)->Alerts` is checked against agreed GraphQL/REST/model and synthetic fixtures. AC5: MHP-0302-POS..MHP-0302-E2E cover nominal, invalid, authorization, retry/rollback, and
- **Access:** deny another seller's evidence and protected resources; premium entitlements and staff role checked server-side when relevant.
- **Idempotency or retry:** duplicate client submit or source error does not double-persist; read-only queries fail with typed coverage/unavailable states.

## Planned touch points
- `infra/monitoring/platform-slos.yaml` (verify path in repo)
