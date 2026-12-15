# Copy/paste agent assignment — MHP-0513

Implement only `MHP-0513`: **Define component states and accessibility across all 49 screens** in the existing Maharashtra Property & Land application repository. This is an assignment brief, not permission to bypass prerequisites.

**Read these local files IN ORDER, not the entire backlog:**
1. `agents/MHP-0513/AGENT_OPS.md`
2. `agents/MHP-0513/PSEUDOCODE.md`
3. `agents/MHP-0513/MICROTASKS.md`
4. `agents/MHP-0513/TEST_PLAN.md`
5. `agents/MHP-0513/HANDOFF.json`

**Required outcome:** One bounded work item for A11Y; implement from V5.3 approved palette and editable screen sources, no guessed backend contracts..

**Hard dependencies:** MHP-0506;MHP-0509. **Entry gate:** UX-PAL-APPROVED; UX-LAYOUT-REVIEW-PENDING.

Before any edit, run `git status --short`, `git rev-parse HEAD`, inspect actual source/config/tests and document whether planned paths and GraphQL/API inputs really exist. If predecessors, approvals, permissions or real contracts are missing, do NOT write speculative production code; return a BLOCKED report with exact missing items and the smallest safe next step. If approved: implement only this story, use relevant pseudocode adapted to actual code, create and run positive, invalid, unauthorized, unavailable, retry and regression cases, and fill HANDOFF with tested SHA, files changed, evidence links, rollback and reviewer.

**Nonnegotiable:** no required seller document uploads; no unconditional clear-title/no-litigation claims; no unauthorized government scraping; don't mix registered sales with ASR or asking price; preserve Evergreen/Ivory/Deep-Ink/Sage design tokens. Never assert tests passed unless executed.
