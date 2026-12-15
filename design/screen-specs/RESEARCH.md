# RESEARCH: Official-source research case — UI contract V5.3

**Status:** Palette approved; screen/layout pending final design review. **Persona:** Staff  
**Route:** `/staff/research/:id`  
**Tier:** Internal  
**Web desktop:** `design/wireframes/desktop/RESEARCH.svg`  
**Mobile:** `design/wireframes/mobile/RESEARCH.svg`

## Purpose and next action
Track authorized land, registration and court-search evidence.

**Primary action:** Record findings.

## Components and placement
- Source log
- Match confidence
- Notes
- Two-person review


**Desktop layout:** staff header > nav > queue > reviewer panel; sticky header 76px; max content 1280px; padding 32px at desktop.

**Mobile layout:** top bar 60px, 16px side gutter, vertical form/sections, 68px safe-area bottom nav, full-width controls and 44px minimum tap target.

## Inputs and validation
- Record source: explicit label, required/optional marker, visible error, keyboard behavior, accessible name, and preserved user input on server failure
- Document reference: explicit label, required/optional marker, visible error, keyboard behavior, accessible name, and preserved user input on server failure
- Match basis: explicit label, required/optional marker, visible error, keyboard behavior, accessible name, and preserved user input on server failure
- Search scope: explicit label, required/optional marker, visible error, keyboard behavior, accessible name, and preserved user input on server failure


## Displayed values and evidence safeguards
- Sources reviewed: show source/method/as-of where relevant; do not fabricate market or verification data
- Open conflicts: show source/method/as-of where relevant; do not fabricate market or verification data
- Evidence age: show source/method/as-of where relevant; do not fabricate market or verification data


## Expected states
- Loading
- Empty
- Error
- Permission denied


## Accessibility & visual acceptance
- Evergreen #17614F on Warm Ivory #FAF8F3 for primary visual hierarchy; Deep Ink #17312D on Soft Sage #EBF4F0 for secondary surfaces.
- Keyboard tab order and visible 2px+ focus outline; text contrast WCAG 2.2 AA target; 44x44 minimum touch target as internal convention.
- Map-based controls must have text/list alternatives; provide empty, loading, error, no-permission states.
- Do not use green as a proof of title or absence of litigation; display a dated evidence assessment with scope and limits.
- Asking price, registered consideration and ASR are different measures and should never be silently merged.

## Definition of done
1. Web and mobile implementation matches layout and palette; no unapproved CSS literals.
2. All interactions have loading/empty/error/disabled states, including keyboard and screen-reader checks.
3. Story-specific tests recorded (unit, component, responsive screenshots 390/768/1440, E2E when data contracts exist).
4. Evidence screenshot IDs and reviewer sign-off linked in CSV; do not mark implemented before changes and tests exist.

## Technical note
Wireframe is an editable source specification, not a functioning screen or approved production design. Planned paths must be verified against the actual repository before code changes.
