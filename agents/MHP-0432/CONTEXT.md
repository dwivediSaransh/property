# Context — MHP-0432

Business purpose: Reviewer records district/taluka/village/survey/Gat/CTS, record type, source date, owner-name mismatch and access notes.

**Only inspect:** nearest models/services/components around `src/web/app/admin/research/land-records/page.tsx` and the upstream outputs from MHP-0430, MHP-0431, MHP-0094. Cross-cutting policies: `docs/INDEPENDENT_VERIFICATION.md`, `docs/DATA_RIGHTS_AND_TRUTH_POLICY.md`.

**Architectural baseline:** Next.js/React web, React Native mobile, .NET/Hot Chocolate GraphQL API, EF Core, SQL Server. Planned path is a *proposal* and must be reconciled to actual repo.

**Trust boundaries:** buyer/seller may declare facts or opt-in, but never assert backend verification status. Only reviewer can approve public check results; internal source records are private. Physical inspection checks physical facts, not title.

**Stop conditions:** unknown government rights, portal captcha/login restricted, missing required database authority, unstated consent, unconfirmed cadastral match, insecure raw document/PII exposure.
