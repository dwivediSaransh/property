# MHP-0251: Implement safe listing edit and unpublish flow

**One atomic scope:** Authorized seller can edit; withdrawal removes public discovery and existing bookmark routes safely. Implement only the declared file/contract plus its closest tests.

| Attribute | Value |
|---|---|
| Epic / Sprint / Wave | EP-44 / S08 / 47 |
| Priority / Owner | P0 / Backend Engineer |
| Gate | G05 (not approved) |
| Hard dependencies | MHP-0250 |
| Status | **Not Started** |
| Planned source file | `services/api/GraphQL/Listings/UpdateAndWithdrawMutations.cs` |
| Time box | 55 min maximum; implement 30, tests and evidence 25 |

## Goal and exact contract
**Input:** `Update(id,patch,version); Withdraw(id,version)`.  
**Output:** `Result`.  
**Expected behavior:** Authorized seller can edit; withdrawal removes public discovery and existing bookmark routes safely. Implement only the declared file/contract plus its closest tests.

## Algorithm in scoped change
Check allowed transitions; commit rowversion; dispatch tombstone outbox; preserve audit history.

## Hard stop conditions
- A predecessor lacks Done evidence, or G05 lacks human approval.
- Planned path conflicts with actual codebase; first report difference and request scoped update.
- Missing rights for official data or missing role/tenant authorization.
- Cannot demonstrate negative and access-denied tests.

## Execution microsteps
1. Read [CONTEXT.md](CONTEXT.md), [IMPLEMENTATION.md](IMPLEMENTATION.md), [TESTS.md](TESTS.md), and [the parent story](../../stories/MHP-0251.md).
2. Verify codebase version and all hard predecessors; inspect nearby file and test conventions.
3. Implement only the `services/api/GraphQL/Listings/UpdateAndWithdrawMutations.cs` contract with typed errors and the specified fallback.
4. Execute the positive, negative, permission and retry tests against synthetic fixtures.
5. Report actual changed files, tested commit SHA, test logs, failing checks, review and rollback.

**Do not self-approve the stage gate or mark Done without actual evidence.**


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
