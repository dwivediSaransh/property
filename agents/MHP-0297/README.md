# MHP-0297: Create accessible common design kit for web and native

**One atomic scope:** Screen reader labels, touch targets and keyboard focus verified on seller/buyer screens. Implement only the declared file/contract plus its closest tests.

| Attribute | Value |
|---|---|
| Epic / Sprint / Wave | EP-52 / S09 / 53 |
| Priority / Owner | P1 / Cross-Functional Lead |
| Gate | G09 (not approved) |
| Hard dependencies | MHP-0296 |
| Status | **Not Started** |
| Planned source file | `packages/ui/src/tokens/accessibility.ts` |
| Time box | 55 min maximum; implement 30, tests and evidence 25 |

## Goal and exact contract
**Input:** `Tokens(typeScale,contrast,spacing,controls)`.  
**Output:** `SharedTheme`.  
**Expected behavior:** Screen reader labels, touch targets and keyboard focus verified on seller/buyer screens. Implement only the declared file/contract plus its closest tests.

## Algorithm in scoped change
Shared semantic status labels; axe/VoiceOver/TalkBack manual UAT matrix.

## Hard stop conditions
- A predecessor lacks Done evidence, or G09 lacks human approval.
- Planned path conflicts with actual codebase; first report difference and request scoped update.
- Missing rights for official data or missing role/tenant authorization.
- Cannot demonstrate negative and access-denied tests.

## Execution microsteps
1. Read [CONTEXT.md](CONTEXT.md), [IMPLEMENTATION.md](IMPLEMENTATION.md), [TESTS.md](TESTS.md), and [the parent story](../../stories/MHP-0297.md).
2. Verify codebase version and all hard predecessors; inspect nearby file and test conventions.
3. Implement only the `packages/ui/src/tokens/accessibility.ts` contract with typed errors and the specified fallback.
4. Execute the positive, negative, permission and retry tests against synthetic fixtures.
5. Report actual changed files, tested commit SHA, test logs, failing checks, review and rollback.

**Do not self-approve the stage gate or mark Done without actual evidence.**


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
