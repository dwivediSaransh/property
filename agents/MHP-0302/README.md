# MHP-0302: Implement SLO dashboard and incident alert correlation

**One atomic scope:** Alert rules cover buyer search, GraphQL, uploads, search index, message and review jobs. Implement only the declared file/contract plus its closest tests.

| Attribute | Value |
|---|---|
| Epic / Sprint / Wave | EP-53 / S12 / 70 |
| Priority / Owner | P0 / Cross-Functional Lead |
| Gate | G10 (not approved) |
| Hard dependencies | MHP-0301 |
| Status | **Not Started** |
| Planned source file | `infra/monitoring/platform-slos.yaml` |
| Time box | 55 min maximum; implement 30, tests and evidence 25 |

## Goal and exact contract
**Input:** `Measure(apiLatency,errorRate,searchLag,jobLag)`.  
**Output:** `Alerts`.  
**Expected behavior:** Alert rules cover buyer search, GraphQL, uploads, search index, message and review jobs. Implement only the declared file/contract plus its closest tests.

## Algorithm in scoped change
Export aggregate service signals; synthetic probes; annotate runbook links and owner.

## Hard stop conditions
- A predecessor lacks Done evidence, or G10 lacks human approval.
- Planned path conflicts with actual codebase; first report difference and request scoped update.
- Missing rights for official data or missing role/tenant authorization.
- Cannot demonstrate negative and access-denied tests.

## Execution microsteps
1. Read [CONTEXT.md](CONTEXT.md), [IMPLEMENTATION.md](IMPLEMENTATION.md), [TESTS.md](TESTS.md), and [the parent story](../../stories/MHP-0302.md).
2. Verify codebase version and all hard predecessors; inspect nearby file and test conventions.
3. Implement only the `infra/monitoring/platform-slos.yaml` contract with typed errors and the specified fallback.
4. Execute the positive, negative, permission and retry tests against synthetic fixtures.
5. Report actual changed files, tested commit SHA, test logs, failing checks, review and rollback.

**Do not self-approve the stage gate or mark Done without actual evidence.**


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
