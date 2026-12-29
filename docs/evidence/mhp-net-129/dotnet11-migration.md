# MHP-NET-129 — .NET 11 migration evidence

Owner explicitly authorized this local migration across seven repositories. SDK **11.0.101** and .NET/ASP.NET Core runtime **11.0.1** are installed. All active application targets in this repository are `net11.0`; no runtime compatibility fallback to .NET 10 was introduced.

## Changes

Align SDK selection, target frameworks, direct runtime-dependent paths, active CI and applicable runtime images. Keep package security auditing, existing assertions, original coding work and production gates. No schema/API/event contract changes and no deployment.

- `Property.Api.ContractTests/Property.Api.ContractTests.csproj`
- `Property.Api/Property.Api.csproj`
- `docs/api/STANDALONE_RUNBOOK.md`
- `global.json`

## Verification

- Build: PASS, zero warnings/errors.
- Tests: dotnet run --project Property.Api.ContractTests/Property.Api.ContractTests.csproj --no-build --no-restore: 31479 contract and real HTTP checks passed.
- Original untracked files checked against saved SHA256 values; no unrelated source deleted.
- Local output logs remain under `.git/agent-tmp/`, not the product source or the dated DiskInventory folder.

## Remaining gates

Exact-head independent review and deployment host .NET 11 qualification remain required. Two pre-existing untracked MarketPartitionPolicy source/test files were preserved unchanged and excluded from migration commits. Original main has 13 local commits and 7 missing remote commits; source was preserved, not force-synchronized.

Independent acceptance is pending. This evidence does not self-approve delivery or authorize publishing, provider changes or production deployment. Retain older machine runtimes until installed-application dependencies have been reviewed; this source migration alone does not prove they are unused.

## Rollback

Revert the scoped migration commit through review; original branch `main` and original revision `304a8c48013eb07cc5b1a47647fc70fb2691bc50` remain unchanged. Do not reset or clean another owner's files.
