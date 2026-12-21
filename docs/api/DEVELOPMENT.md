# Property API historical baseline

The current portable API is documented in [STANDALONE_RUNBOOK.md](STANDALONE_RUNBOOK.md). The following original foundation description is retained as historical provenance, not the full current API surface.

ASP.NET Core port of the existing isolated Property Nest foundation behavior,
serving the same neutral contract for Angular and React Native. MHP-NET-001 owns
this local parity candidate. It binds only to 127.0.0.1:5087 and exposes only
`GET /property/foundation`. Private research remains an application port with a
denied-by-default adapter. Headers never create a trusted server principal.

```powershell
dotnet restore Property.Api.ContractTests/Property.Api.ContractTests.csproj --ignore-failed-sources
dotnet build Property.Api/Property.Api.csproj --no-restore
dotnet run --project Property.Api.ContractTests/Property.Api.ContractTests.csproj --no-restore
dotnet run --project Property.Api/Property.Api.csproj --no-restore
```

There are no external NuGet dependencies. Contract checks use the installed .NET
framework and a real ephemeral loopback Kestrel server, without a database,
credentials, live source records, provider requests or paid routes.

Legacy provenance: `property-foundation.service.ts`,
`property-foundation.controller.ts`, `property.module.ts` and
`property-foundation.spec.ts` under services/coefficiant-api. They remain intact
as historical and rollback inputs. Existing Done Candidate work is not relabeled
reviewed .NET completion. Client cutover, legacy module retirement, actual shared
identity/session adapters, persistence, GraphQL workflows and release acceptance
remain separately gated by the audit and migration plan.

Reuse: framework DI, HTTP, JSON and cancellation primitives are used directly.
The Property response/principal policy is app-owned. Coefficiant.Core currently
has no accepted built packages, so this service does not claim shared-package
adoption or copy a generic config/identity/consent/entitlement engine. Replace the
default deny port only through an independently reviewed shared platform adapter.
