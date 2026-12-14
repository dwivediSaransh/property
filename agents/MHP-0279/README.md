# MHP-0279: Implement robust comparables normalization and exclusions

**One atomic scope:** Separate land from flat, use correct area denominator and clearly label sample distance. Implement only the declared file/contract plus its closest tests.

| Attribute | Value |
|---|---|
| Epic / Sprint / Wave | EP-49 / S08 / 48 |
| Priority / Owner | P0 / Backend Engineer |
| Gate | G11 (not approved) |
| Hard dependencies | MHP-0278 |
| Status | **Not Started** |
| Planned source file | `services/market/analytics/ComparableSaleNormalizer.cs` |
| Time box | 55 min maximum; implement 30, tests and evidence 25 |

## Goal and exact contract
**Input:** `Normalize(deed,unit,builtArea,landArea)`.  
**Output:** `ComparableOrExclude`.  
**Expected behavior:** Separate land from flat, use correct area denominator and clearly label sample distance. Implement only the declared file/contract plus its closest tests.

## Algorithm in scoped change
Classify instrument; compute INR per sq ft and INR per acre with documented units; record exclusion reasons.

## Hard stop conditions
- A predecessor lacks Done evidence, or G11 lacks human approval.
- Planned path conflicts with actual codebase; first report difference and request scoped update.
- Missing rights for official data or missing role/tenant authorization.
- Cannot demonstrate negative and access-denied tests.

## Execution microsteps
1. Read [CONTEXT.md](CONTEXT.md), [IMPLEMENTATION.md](IMPLEMENTATION.md), [TESTS.md](TESTS.md), and [the parent story](../../stories/MHP-0279.md).
2. Verify codebase version and all hard predecessors; inspect nearby file and test conventions.
3. Implement only the `services/market/analytics/ComparableSaleNormalizer.cs` contract with typed errors and the specified fallback.
4. Execute the positive, negative, permission and retry tests against synthetic fixtures.
5. Report actual changed files, tested commit SHA, test logs, failing checks, review and rollback.

**Do not self-approve the stage gate or mark Done without actual evidence.**


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
