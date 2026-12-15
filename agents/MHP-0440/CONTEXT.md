# Context — MHP-0440

Business purpose: Exercise seller draft -> moderate -> searchable -> staff source lookup -> optional field visit -> QA -> updated buyer status.

**Only inspect:** nearest models/services/components around `tests/e2e/independent-verification.spec.ts` and the upstream outputs from MHP-0438, MHP-0439, MHP-0228, MHP-0247. Cross-cutting policies: `docs/INDEPENDENT_VERIFICATION.md`, `docs/DATA_RIGHTS_AND_TRUTH_POLICY.md`.

**Architectural baseline:** Next.js/React web, React Native mobile, .NET/Hot Chocolate GraphQL API, EF Core, SQL Server. Planned path is a *proposal* and must be reconciled to actual repo.

**Trust boundaries:** buyer/seller may declare facts or opt-in, but never assert backend verification status. Only reviewer can approve public check results; internal source records are private. Physical inspection checks physical facts, not title.

**Stop conditions:** unknown government rights, portal captcha/login restricted, missing required database authority, unstated consent, unconfirmed cadastral match, insecure raw document/PII exposure.
