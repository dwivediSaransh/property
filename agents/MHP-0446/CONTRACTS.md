# MHP-0446 — contract and behavior

## Input
- User input/event must be represented in typed component state, not freehand DOM mutation.
- Read semantic token aliases from `design/tokens/tokens.json`. Do not hardcode palette values in components.
- Read context fields from existing GraphQL schema/client definitions, not assumed payloads.

## Happy contract
Given an allowed user and correct input, **Reduced motion disables nonessential animation and focus stays visible**.

## Error/negative contract
Given disallowed, incomplete or unavailable state, **No focus trapped behind sticky header or drawer**.

## State matrix
- Idle: actual label, available CTA, visual affordance and accessible name.
- Loading: non-blocking indicator; no duplicate mutation; source as-of when old data shown.
- Empty: non-pretend message, clear next step, never fabricate data.
- Invalid: inline message + error summary + focus management.
- Disabled: reason in adjacent text, not only muted color.
- Offline/server error: retry/fallback with persisted intent if safe.
- Auth/permission denied: no PII leakage, access-controlled states.

## Proposed file / stories
- `design/guidelines/Accessibility.md`; prerequisite `MHP-0445`; legacy alignment `MHP-0148`.

## Acceptance criteria (Gherkin)
```gherkin
Scenario: Valid workflow
  Given the user has permission and the required source data is available
  When the user completes the documented interaction
  Then Reduced motion disables nonessential animation and focus stays visible

Scenario: Missing, invalid or unapproved state
  Given the input or data scope is invalid or unavailable
  When the user attempts the interaction
  Then No focus trapped behind sticky header or drawer

Scenario: Accessible interaction
  Given a keyboard or assistive-technology user
  When they navigate through the control and its errors
  Then focus is visible and the action is available without pointer-only gestures
```
