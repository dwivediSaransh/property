# Standalone Property API developer setup

ASP.NET Core net10.0 preview API with no external NuGet/database/provider dependency. Runtime binds numeric loopback only; no actual provider access or customer data. The 95 MHP-NET authored/reviewed slices are migrated from the canonical Coefficiant backend, whose shared ledger remains authoritative.

Run from standalone Property repository root:

    dotnet restore Property.Api.sln --ignore-failed-sources
    dotnet build Property.Api.sln --no-restore
    dotnet run --project Property.Api/Property.Api.csproj --no-build --no-restore

Contract tests are an executable with real ephemeral Kestrel HTTP checks, not a conventional test SDK. All backend contract JSON inputs are committed under contracts/api-preview. The cross-layer suite requires real Angular/mobile/shared foundation sources and compiled public-status export; prepare bounded ignored local projection (not copied into Git) from an explicit exact Coefficiant commit:

    python -B scripts/prepare_property_parity.py --source <canonical-client-checkout> --source-origin <verified-client-origin> --revision 6f4a6ee399fb4b5732447850d22a994d7f6d4589
    dotnet run --project Property.Api.ContractTests/Property.Api.ContractTests.csproj --no-build --no-restore

The .property-parity directory is local test input, not application dependency. No frontend source copied or published from private monorepo. Use focused flags to test backend slices independently where original runner supports them. A failed cross-layer check remains a failed check. NET-065 checks localized registry coverage, null-not-zero behavior and accessible template bindings, not a fixed uppercase badge caption. Set PROPERTY_REPO_ROOT to standalone root only if auto-discovery is insufficient.

Canonical backlog, human gates and frontend/mobile ownership remain in Coefficiant. The isolated migration manifest is static evidence, not a second mutable backlog. Do not run production data, credential, deployment, payment or provider integration under this local synthetic API.

## Public hosted CI

The focused backend contract gate runs the existing MahaRERA, Municipal Tax, CERSAI and ASR synthetic validators/services/real loopback endpoint suites that require only committed standalone inputs. It is explicitly a focused gate, not full regression or cross-layer parity approval. The default full contract executable remains unchanged and fail-closed when the exact private Coefficiant projection is absent; before integrated delivery run that independent full gate against the authorized projection, never copy private sources into public CI. No SQL migrations/persistence or production/provider access currently exist; add isolated real SQL integration and migration validation when introducing them.
