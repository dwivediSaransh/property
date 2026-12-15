# Copy/paste agent assignment — MHP-0318

Implement only `MHP-0318`: **Add quarantine, reconciliation and completeness dashboard contract** in the existing Maharashtra Property & Land application repository. This is an assignment brief, not permission to bypass prerequisites.

**Read these local files IN ORDER, not the entire backlog:**
1. `agents/MHP-0318/AGENT_OPS.md`
2. `agents/MHP-0318/PSEUDOCODE.md`
3. `agents/MHP-0318/MICROTASKS.md`
4. `agents/MHP-0318/TEST_PLAN.md`
5. `agents/MHP-0318/HANDOFF.json`

**Required outcome:** Expose accepted/rejected/unknown counts, coverage gaps and provenance percentage.

**Hard dependencies:** MHP-0317;MHP-0311. **Entry gate:** G-PMI-SOURCE.

Before any edit, run `git status --short`, `git rev-parse HEAD`, inspect actual source/config/tests and document whether planned paths and GraphQL/API inputs really exist. If predecessors, approvals, permissions or real contracts are missing, do NOT write speculative production code; return a BLOCKED report with exact missing items and the smallest safe next step. If approved: implement only this story, use relevant pseudocode adapted to actual code, create and run positive, invalid, unauthorized, unavailable, retry and regression cases, and fill HANDOFF with tested SHA, files changed, evidence links, rollback and reviewer.

**Nonnegotiable:** no required seller document uploads; no unconditional clear-title/no-litigation claims; no unauthorized government scraping; don't mix registered sales with ASR or asking price; preserve Evergreen/Ivory/Deep-Ink/Sage design tokens. Never assert tests passed unless executed.
