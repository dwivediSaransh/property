# MHP-0563 — test plan

**No tests have been executed by this planning pass.** All fixtures are synthetic.

| ID | Arrange | Expected | Evidence |
|---|---|---|---|
| MHP-0563-HAPPY | Authorized actor valid fixture | No fake empty values; GraphQL response and typed UI state per screen contract | Result + expected persisted/read state |
| MHP-0563-INVALID | Malformed fields, contradictory area units or missing required field | Typed INVALID_INPUT; no unintended persistence | Error ID + unchanged state |
| MHP-0563-DENIED | Guest / cross-account / unauthorized staff role | FORBIDDEN; no PII or side effects | 403 / resolver exception + audit evidence |
| MHP-0563-MISSING | Missing record, source rights or unavailable source | Typed NOT_FOUND / UNAVAILABLE; never invent a value | Null-safe UI state or explicit blocking reason |
| MHP-0563-RETRY | Duplicate submission or network retry | Stable idempotent result; no double charge/lead/listing | Database count or event log |
| MHP-0563-REGRESSION | Existing relevant fixture and approved contract | Earlier story behavior remains identical | CI + screenshot or schema comparison |

## Bound UI/API field checks
- `INSPECTCHECK-C01` Checklist: value `inspection.checklist` → `inspectionAssignment` `inspectionAssignment`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `INSPECTCHECK-C02` Notes: value `research.notes` → `inspectionAssignment` `inspectionAssignment`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `INSPECTCHECK-C03` Photo evidence: value `inspection.photos` → `inspectionAssignment` `inspectionAssignment`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `INSPECTCHECK-C04` Location consent: value `inspection.locationConsent` → `inspectionAssignment` `inspectionAssignment`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `INSPECTCHECK-F01` Site access: value `inspection.siteAccess` → `inspectionAssignment` `inspectionAssignment`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `INSPECTCHECK-F02` Road frontage: value `inspection.roadFrontage` → `inspectionAssignment` `inspectionAssignment`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `INSPECTCHECK-F03` Visible structures: value `inspection.visibleStructures` → `inspectionAssignment` `inspectionAssignment`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `INSPECTCHECK-F04` Observed use: value `inspection.observedUse` → `inspectionAssignment` `inspectionAssignment`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `INSPECTCHECK-CTA` Primary Button: value `ui.primaryAction` → `submitInspectionForReview` `inspectionAssignment`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.

## Real execution commands — use only if present in repository
```sh
# Discover scripts/projects first; don't assume these paths or commands exist.
cat package.json  # when Next.js/React Native repo exists
find . -name '*.sln' -o -name '*.csproj' | head
# dotnet test <discovered-test-project>
# npm run test -- --runInBand  (only if configured)
# npx playwright test <target-spec>  (only if configured)
```

## Completion rule
Only record PASS with command, observed output, commit SHA, target environment, tester, review. If unavailable, keep Not Run/Blocked. Do not treat a test-plan row as passed evidence.
