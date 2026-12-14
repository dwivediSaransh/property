# Reference architecture (design, not implemented)

```mermaid
flowchart LR
  Web[Next.js buyer/seller/admin] --> GQL[ASP.NET Core Hot Chocolate GraphQL]
  Native[React Native Android/iOS] --> GQL
  GQL --> Core[Modular Domain/Application]
  Core --> SQL[(SQL Server/Azure SQL)]
  Core --> Vault[Private Evidence Vault + Malware Quarantine]
  Core --> Outbox[Transactional Outbox]
  Outbox --> Worker[Idempotent Worker]
  Worker --> Search[(Public Listing Search Projection)]
  Worker --> Alerts[Push/Email opt-in]
  Rights[Human Data Rights + Licences] --> Import[Manual/Licensed Deed Staging]
  Import --> Metrics[(Privacy-safe Market Aggregates)]
  Metrics --> GQL
  Reviewer[Authorized Verification Reviewer] --> Core
```

**Invariants:** Public listing cannot expose raw deed/identity docs; source coverage accompanies trust and sold metrics; no source implies clear-title certification. Outbox and index are eventual-consistency. GraphQL field authorization is applied server side.

## Domain boundaries
- Identity & Consent; Property & Parcel; Listing, Media & Moderation; Geography & Search; Lead/Message/Visit/Offer; Evidence & Legal Review; Market Ingestion & Aggregates; Ops & Support.
- IDs must not collapse across Property, Parcel, Listing, Seller and Evidence.
- Monorepo service paths are tentative until local checkout is inspected; no code was implemented by this plan.
