# Copy/paste agent assignment — MHP-0458

Implement only `MHP-0458`: **Implement compact mobile header and bottom tabs** in the existing Maharashtra Property & Land application repository. This is an assignment brief, not permission to bypass prerequisites.

**Read these local files IN ORDER, not the entire backlog:**
1. `agents/MHP-0458/AGENT_OPS.md`
2. `agents/MHP-0458/PSEUDOCODE.md`
3. `agents/MHP-0458/MICROTASKS.md`
4. `agents/MHP-0458/TEST_PLAN.md`
5. `agents/MHP-0458/HANDOFF.json`

**Required outcome:** safe-area native/web navigation. Concrete UX behavior: 390px layout shows Explore/Saved/Sell/Profile and location. Legacy alignment: MHP-0283..

**Hard dependencies:** MHP-0457. **Entry gate:** UX-G01.

Before any edit, run `git status --short`, `git rev-parse HEAD`, inspect actual source/config/tests and document whether planned paths and GraphQL/API inputs really exist. If predecessors, approvals, permissions or real contracts are missing, do NOT write speculative production code; return a BLOCKED report with exact missing items and the smallest safe next step. If approved: implement only this story, use relevant pseudocode adapted to actual code, create and run positive, invalid, unauthorized, unavailable, retry and regression cases, and fill HANDOFF with tested SHA, files changed, evidence links, rollback and reviewer.

**Nonnegotiable:** no required seller document uploads; no unconditional clear-title/no-litigation claims; no unauthorized government scraping; don't mix registered sales with ASR or asking price; preserve Evergreen/Ivory/Deep-Ink/Sage design tokens. Never assert tests passed unless executed.
