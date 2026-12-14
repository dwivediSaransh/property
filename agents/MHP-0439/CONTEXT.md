# Context — MHP-0439

Business purpose: Web/native seller wizard contains only listing facts, role declaration, opt-in, optional photos and preview, no legal papers.

**Only inspect:** nearest models/services/components around `src/shared/contracts/listing-intake.ts` and the upstream outputs from MHP-0430, MHP-0035, MHP-0050. Cross-cutting policies: `docs/INDEPENDENT_VERIFICATION.md`, `docs/DATA_RIGHTS_AND_TRUTH_POLICY.md`.

**Architectural baseline:** Next.js/React web, React Native mobile, .NET/Hot Chocolate GraphQL API, EF Core, SQL Server. Planned path is a *proposal* and must be reconciled to actual repo.

**Trust boundaries:** buyer/seller may declare facts or opt-in, but never assert backend verification status. Only reviewer can approve public check results; internal source records are private. Physical inspection checks physical facts, not title.

**Stop conditions:** unknown government rights, portal captcha/login restricted, missing required database authority, unstated consent, unconfirmed cadastral match, insecure raw document/PII exposure.
