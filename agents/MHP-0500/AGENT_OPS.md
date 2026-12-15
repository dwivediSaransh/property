# MHP-0500 — Publish component documentation and token contract tests

**Type:** API_CONTRACT | **Epic:** EP-82 — Accessibility, visual regression and UX launch approval | **Sprint:** S41 | **Priority:** P1  
**Current evidence-backed status:** Not Started | **Estimate (planning only):** 50 minutes  
**Prerequisites:** MHP-0499 | **Gate:** UX-G03

## One-sentence assignment
storybook catalog / reference docs. Concrete UX behavior: Every control lists props, states, variants and at least one test. Legacy alignment: MHP-0149.

## In scope
- Deliver only the behavior for **Publish component documentation and token contract tests** and the quoted acceptance criteria below.
- Target the *planned* paths: `design/components/Component_Inventory.csv`. Confirm paths/names in repository before editing.
- Input: `Design tokens + screen inventory + existing GraphQL schema; never invent API response`.
- Output: `Implemented, tested storybook catalog / reference docs with explicit error/empty/loading states`.
- Write or update the smallest focused automated tests; include privacy/authorization edge where applicable.

## Out of scope
- Rebuilding unrelated modules, changing approved brand colors, claiming government title certainty, assuming access to official bulk APIs, inserting mock observations in production, introducing mandatory seller-document uploads.

## Small-context read order (four documents)
1. This `AGENT_OPS.md` (scope, prerequisites, steps).
2. `PSEUDOCODE.md` (logic; explicitly **not** pretested implementation).
3. `TEST_PLAN.md` (fixtures and observable results).
4. `HANDOFF.json` (machine-readable evidence and owner contract). Read existing `CONTEXT.md`, `CONTRACTS.md`, `README.md` only as needed, plus `../../stories/MHP-0500.md`.

## STOP before coding
1. Confirm `git status --short`, `git branch --show-current`, `git rev-parse HEAD`. Never overwrite uncommitted changes.
2. Resolve hard predecessors `MHP-0499`: each must have a reviewed **Done** record, real test evidence and accepted output. A CSV that says Not Started is NOT approval.
3. Check gate `UX-G03`; if pending, hold protected work. You may prepare local synthetic tests or documentation without invoking unapproved external systems.
4. Compare planned target paths against actual repository. Paths are still proposed and must be verified.
5. If real GraphQL schema differs from docs, record an ADR/contract discrepancy and stop incompatible edits.
6. Check account-level access and avoid treating demo fixtures as production data.

## Implementation plan — one scope only
1. **Inspect:** locate existing module/component and nearest tests. Record resolved path, actual method/operation name, schema and current behavior.
2. **Contract:** write the smallest input/output type and errors for `Publish component documentation and token contract tests`; preserve backward compatibility.
3. **Logic:** apply the specific algorithm in `PSEUDOCODE.md`; replace placeholder names with repository classes and real domain constraints.
4. **Persistence/transport:** if mutation, enforce authorization, idempotency, transaction boundaries and audit; if read, enforce filtering, pagination, data coverage and role-safe projection.
5. **UI parity:** if any UI affected, bind actual input values to typed operation; show loading, empty, invalid, denied, network error, source-unavailable and success; respect V5.3 tokens and screen layout.
6. **Tests:** execute the scenario matrix in `TEST_PLAN.md`, negative first when changing authorization/data.
7. **Evidence:** record actual diff paths, tested commit SHA, commands, output, access review, visual screenshot (UI only), and rollback procedure. Then request reviewer approval; don't self-mark Done.

## Story-specific acceptance criteria (must all be checked)
Given valid context, when the control/view is used, then Every control lists props, states, variants and at least one test. Given missing or invalid context, then Undocumented component or token alias fails design build. Keyboard and screen reader requirements apply; mobile touch target >=44 logical px.

## Domain risk / blockers
Brand not approved; proposed code paths require repository mapping

**External prerequisites:** Legal review for claims and maps/data rights as applicable  
**Rollback plan:** Revert feature change at design/components/Component_Inventory.csv; preserve old screen or safe server-gated fallback
