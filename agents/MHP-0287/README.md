# MHP-0287: Implement notification consent, secure tokens and safe logout

**One atomic scope:** Opt-in visits/inquiries deliver notifications with minimal data. Implement only the declared file/contract plus its closest tests.

| Attribute | Value |
|---|---|
| Epic / Sprint / Wave | EP-50 / S12 / 67 |
| Priority / Owner | P0 / Mobile Engineer |
| Gate | G12 (not approved) |
| Hard dependencies | MHP-0286 |
| Status | **Not Started** |
| Planned source file | `apps/mobile/src/services/notifications/NotificationRegistration.ts` |
| Time box | 55 min maximum; implement 30, tests and evidence 25 |

## Goal and exact contract
**Input:** `Register(device,actor,optIn)`.  
**Output:** `DeviceRegistration`.  
**Expected behavior:** Opt-in visits/inquiries deliver notifications with minimal data. Implement only the declared file/contract plus its closest tests.

## Algorithm in scoped change
APNs/FCM via secure server registration; rotate token, revoke at logout; tests with fake provider.

## Hard stop conditions
- A predecessor lacks Done evidence, or G12 lacks human approval.
- Planned path conflicts with actual codebase; first report difference and request scoped update.
- Missing rights for official data or missing role/tenant authorization.
- Cannot demonstrate negative and access-denied tests.

## Execution microsteps
1. Read [CONTEXT.md](CONTEXT.md), [IMPLEMENTATION.md](IMPLEMENTATION.md), [TESTS.md](TESTS.md), and [the parent story](../../stories/MHP-0287.md).
2. Verify codebase version and all hard predecessors; inspect nearby file and test conventions.
3. Implement only the `apps/mobile/src/services/notifications/NotificationRegistration.ts` contract with typed errors and the specified fallback.
4. Execute the positive, negative, permission and retry tests against synthetic fixtures.
5. Report actual changed files, tested commit SHA, test logs, failing checks, review and rollback.

**Do not self-approve the stage gate or mark Done without actual evidence.**


## V5.5 AgentOps audit addendum

Read [`AGENT_OPS.md`](AGENT_OPS.md), then [`PSEUDOCODE.md`](PSEUDOCODE.md) and [`TEST_PLAN.md`](TEST_PLAN.md). The machine-readable handoff is [`HANDOFF.json`](HANDOFF.json). These are *planning-only*; reconcile actual paths and server contracts first.
