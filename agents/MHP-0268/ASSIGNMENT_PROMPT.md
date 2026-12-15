# Copy/paste agent assignment — MHP-0268

Implement only `MHP-0268`: **Record agent and developer authority declarations for internal staff review** in the existing Maharashtra Property & Land application repository. This is an assignment brief, not permission to bypass prerequisites.

**Read these local files IN ORDER, not the entire backlog:**
1. `agents/MHP-0268/AGENT_OPS.md`
2. `agents/MHP-0268/PSEUDOCODE.md`
3. `agents/MHP-0268/MICROTASKS.md`
4. `agents/MHP-0268/TEST_PLAN.md`
5. `agents/MHP-0268/HANDOFF.json`

**Required outcome:** Agent/developer self-declares mandate or representation role; internal staff checks authority via permitted sources or lawful direct confirmation. No deed or mandate file mandatory in app..

**Hard dependencies:** MHP-0267;MHP-0439. **Entry gate:** G04.

Before any edit, run `git status --short`, `git rev-parse HEAD`, inspect actual source/config/tests and document whether planned paths and GraphQL/API inputs really exist. If predecessors, approvals, permissions or real contracts are missing, do NOT write speculative production code; return a BLOCKED report with exact missing items and the smallest safe next step. If approved: implement only this story, use relevant pseudocode adapted to actual code, create and run positive, invalid, unauthorized, unavailable, retry and regression cases, and fill HANDOFF with tested SHA, files changed, evidence links, rollback and reviewer.

**Nonnegotiable:** no required seller document uploads; no unconditional clear-title/no-litigation claims; no unauthorized government scraping; don't mix registered sales with ASR or asking price; preserve Evergreen/Ivory/Deep-Ink/Sage design tokens. Never assert tests passed unless executed.
