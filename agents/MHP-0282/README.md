# MHP-0282: Build market tiles with explicit fallback on web and mobile

**One atomic scope:** Show sold medians and monthly counts with coverage warnings where lawful data exists. Implement only the declared file/contract plus its closest tests.

| Attribute | Value |
|---|---|
| Epic / Sprint / Wave | EP-49 / S11 / 65 |
| Priority / Owner | P0 / Cross-Functional Lead |
| Gate | G11 (not approved) |
| Hard dependencies | MHP-0281;MHP-0270 |
| Status | **Not Started** |
| Planned source file | `packages/ui/src/market/MarketInsightTiles.tsx` |
| Time box | 55 min maximum; implement 30, tests and evidence 25 |

## Goal and exact contract
**Input:** `Render(snapshot)`.  
**Output:** `SoldCountPriceTrendCoverageUI`.  
**Expected behavior:** Show sold medians and monthly counts with coverage warnings where lawful data exists. Implement only the declared file/contract plus its closest tests.

## Algorithm in scoped change
Reuse generated GraphQL types; implement aria labels, locale-specific units and mobile native wrapper.

## Hard stop conditions
- A predecessor lacks Done evidence, or G11 lacks human approval.
- Planned path conflicts with actual codebase; first report difference and request scoped update.
- Missing rights for official data or missing role/tenant authorization.
- Cannot demonstrate negative and access-denied tests.

## Execution microsteps
1. Read [CONTEXT.md](CONTEXT.md), [IMPLEMENTATION.md](IMPLEMENTATION.md), [TESTS.md](TESTS.md), and [the parent story](../../stories/MHP-0282.md).
2. Verify codebase version and all hard predecessors; inspect nearby file and test conventions.
3. Implement only the `packages/ui/src/market/MarketInsightTiles.tsx` contract with typed errors and the specified fallback.
4. Execute the positive, negative, permission and retry tests against synthetic fixtures.
5. Report actual changed files, tested commit SHA, test logs, failing checks, review and rollback.

**Do not self-approve the stage gate or mark Done without actual evidence.**


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
