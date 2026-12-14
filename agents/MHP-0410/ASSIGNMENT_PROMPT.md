# Copy/paste agent assignment — MHP-0410

Implement only `MHP-0410`: **Define staff-acquired deed retention; no seller-upload requirement** in the existing Maharashtra Property & Land application repository. This is an assignment brief, not permission to bypass prerequisites.

**Read these local files IN ORDER, not the entire backlog:**
1. `agents/MHP-0410/AGENT_OPS.md`
2. `agents/MHP-0410/PSEUDOCODE.md`
3. `agents/MHP-0410/MICROTASKS.md`
4. `agents/MHP-0410/TEST_PLAN.md`
5. `agents/MHP-0410/HANDOFF.json`

**Required outcome:** Authorized purchased/official deed handling: access rights, purpose, encryption, redaction, TTL and audit. Seller uploads not part of required workflow..

**Hard dependencies:** MHP-0409;MHP-0315. **Entry gate:** Rights approved for live records; synthetic work allowed.

Before any edit, run `git status --short`, `git rev-parse HEAD`, inspect actual source/config/tests and document whether planned paths and GraphQL/API inputs really exist. If predecessors, approvals, permissions or real contracts are missing, do NOT write speculative production code; return a BLOCKED report with exact missing items and the smallest safe next step. If approved: implement only this story, use relevant pseudocode adapted to actual code, create and run positive, invalid, unauthorized, unavailable, retry and regression cases, and fill HANDOFF with tested SHA, files changed, evidence links, rollback and reviewer.

**Nonnegotiable:** no required seller document uploads; no unconditional clear-title/no-litigation claims; no unauthorized government scraping; don't mix registered sales with ASR or asking price; preserve Evergreen/Ivory/Deep-Ink/Sage design tokens. Never assert tests passed unless executed.
