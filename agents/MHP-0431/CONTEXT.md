# Context — MHP-0431

Business purpose: Persist staff-provided source reference, visited date, lookup scope, access permission, hash, redacted summary and retention.

**Only inspect:** nearest models/services/components around `src/api/Verification/OfficialLookupEvidence.cs` and the upstream outputs from MHP-0428, MHP-0429, MHP-0086. Cross-cutting policies: `docs/INDEPENDENT_VERIFICATION.md`, `docs/DATA_RIGHTS_AND_TRUTH_POLICY.md`.

**Architectural baseline:** Next.js/React web, React Native mobile, .NET/Hot Chocolate GraphQL API, EF Core, SQL Server. Planned path is a *proposal* and must be reconciled to actual repo.

**Trust boundaries:** buyer/seller may declare facts or opt-in, but never assert backend verification status. Only reviewer can approve public check results; internal source records are private. Physical inspection checks physical facts, not title.

**Stop conditions:** unknown government rights, portal captcha/login restricted, missing required database authority, unstated consent, unconfirmed cadastral match, insecure raw document/PII exposure.
