# Contract-guided UI and backend architecture

```mermaid
flowchart LR
  WEB[Next.js web / approved wireframes] --> CLIENT[Shared generated GraphQL types + fetch policy]
  RN[React Native / typed screen navigation] --> CLIENT
  CLIENT --> GQL[ASP.NET Core Hot Chocolate GraphQL]
  CLIENT --> REST[REST presigned optional-media / external webhooks]
  GQL --> POLICY[Server-side auth, consent, entitlement, source rights]
  REST --> POLICY
  POLICY --> SVC[Domain application services]
  SVC --> SQL[(SQL Server via EF Core)]
  SVC --> GOV[Authorized official-source / licensed adapters]
  SVC --> AUDIT[(Audit / outbox)]
```

**Query:** screen filters → generated query variables → resolver → policies + domain service → EF/approved adapter → typed response → accessible UI.  **Mutation:** user controls → typed input and idempotency key → server ownership + validation → transactional EF mutation/outbox → response/field errors → UI confirmation.  Under no circumstances is an empty court search automatically labelled no litigation.
