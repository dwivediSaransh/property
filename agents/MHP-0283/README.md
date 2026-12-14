# MHP-0283: Implement React Native typed navigation and deep link allowlist

**One atomic scope:** Guest searches and opens listing; restricted routes redirect through auth and return to target. Implement only the declared file/contract plus its closest tests.

| Attribute | Value |
|---|---|
| Epic / Sprint / Wave | EP-50 / S10 / 55 |
| Priority / Owner | P0 / Mobile Engineer |
| Gate | G12 (not approved) |
| Hard dependencies | MHP-0166;MHP-0217;MHP-0229 |
| Status | **Not Started** |
| Planned source file | `apps/mobile/src/navigation/AppNavigator.tsx` |
| Time box | 55 min maximum; implement 30, tests and evidence 25 |

## Goal and exact contract
**Input:** `Navigate(link,authState)`.  
**Output:** `AllowedScreen`.  
**Expected behavior:** Guest searches and opens listing; restricted routes redirect through auth and return to target. Implement only the declared file/contract plus its closest tests.

## Algorithm in scoped change
Define typed stacks; prevent duplicate navigation; preserve back stack.

## Hard stop conditions
- A predecessor lacks Done evidence, or G12 lacks human approval.
- Planned path conflicts with actual codebase; first report difference and request scoped update.
- Missing rights for official data or missing role/tenant authorization.
- Cannot demonstrate negative and access-denied tests.

## Execution microsteps
1. Read [CONTEXT.md](CONTEXT.md), [IMPLEMENTATION.md](IMPLEMENTATION.md), [TESTS.md](TESTS.md), and [the parent story](../../stories/MHP-0283.md).
2. Verify codebase version and all hard predecessors; inspect nearby file and test conventions.
3. Implement only the `apps/mobile/src/navigation/AppNavigator.tsx` contract with typed errors and the specified fallback.
4. Execute the positive, negative, permission and retry tests against synthetic fixtures.
5. Report actual changed files, tested commit SHA, test logs, failing checks, review and rollback.

**Do not self-approve the stage gate or mark Done without actual evidence.**


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
