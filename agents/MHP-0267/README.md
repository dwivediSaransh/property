# MHP-0267: Create commercial, flat, land, warehouse adaptive steps

**One atomic scope:** Show plot FSI/NA, flat OC/CC/RERA, warehouse zoning and access fields by class. Implement only the declared file/contract plus its closest tests.

| Attribute | Value |
|---|---|
| Epic / Sprint / Wave | EP-47 / S11 / 61 |
| Priority / Owner | P0 / Web Engineer |
| Gate | G04 (not approved) |
| Hard dependencies | MHP-0266 |
| Status | **Not Started** |
| Planned source file | `apps/web/src/features/seller/PropertyTypeSteps.tsx` |
| Time box | 55 min maximum; implement 30, tests and evidence 25 |

## Goal and exact contract
**Input:** `StepConfig(propertyType,subtype)`.  
**Output:** `Fields[]`.  
**Expected behavior:** Show plot FSI/NA, flat OC/CC/RERA, warehouse zoning and access fields by class. Implement only the declared file/contract plus its closest tests.

## Algorithm in scoped change
Render typed schema with accessible localized validation and preview.

## Hard stop conditions
- A predecessor lacks Done evidence, or G04 lacks human approval.
- Planned path conflicts with actual codebase; first report difference and request scoped update.
- Missing rights for official data or missing role/tenant authorization.
- Cannot demonstrate negative and access-denied tests.

## Execution microsteps
1. Read [CONTEXT.md](CONTEXT.md), [IMPLEMENTATION.md](IMPLEMENTATION.md), [TESTS.md](TESTS.md), and [the parent story](../../stories/MHP-0267.md).
2. Verify codebase version and all hard predecessors; inspect nearby file and test conventions.
3. Implement only the `apps/web/src/features/seller/PropertyTypeSteps.tsx` contract with typed errors and the specified fallback.
4. Execute the positive, negative, permission and retry tests against synthetic fixtures.
5. Report actual changed files, tested commit SHA, test logs, failing checks, review and rollback.

**Do not self-approve the stage gate or mark Done without actual evidence.**


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
