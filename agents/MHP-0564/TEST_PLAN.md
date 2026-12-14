# MHP-0564 — test plan

**No tests have been executed by this planning pass.** All fixtures are synthetic.

| ID | Arrange | Expected | Evidence |
|---|---|---|---|
| MHP-0564-HAPPY | Authorized actor valid fixture | No fake empty values; GraphQL response and typed UI state per screen contract | Result + expected persisted/read state |
| MHP-0564-INVALID | Malformed fields, contradictory area units or missing required field | Typed INVALID_INPUT; no unintended persistence | Error ID + unchanged state |
| MHP-0564-DENIED | Guest / cross-account / unauthorized staff role | FORBIDDEN; no PII or side effects | 403 / resolver exception + audit evidence |
| MHP-0564-MISSING | Missing record, source rights or unavailable source | Typed NOT_FOUND / UNAVAILABLE; never invent a value | Null-safe UI state or explicit blocking reason |
| MHP-0564-RETRY | Duplicate submission or network retry | Stable idempotent result; no double charge/lead/listing | Database count or event log |
| MHP-0564-REGRESSION | Existing relevant fixture and approved contract | Earlier story behavior remains identical | CI + screenshot or schema comparison |

## Bound UI/API field checks
- `SOURCEAUDIT-C01` Audit table: value `audit.events[]` → `sourceAuditEvents` `sourceAuditEvents`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `SOURCEAUDIT-C02` Access logs: value `audit.accessEvents[]` → `sourceAuditEvents` `sourceAuditEvents`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `SOURCEAUDIT-C03` Expiry alerts: value `source.expiry` → `sourceAuditEvents` `sourceAuditEvents`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `SOURCEAUDIT-C04` Source status: value `source.status` → `sourceAuditEvents` `sourceAuditEvents`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `SOURCEAUDIT-F01` Source: value `filters.sourceId` → `sourceAuditEvents` `sourceAuditEvents`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `SOURCEAUDIT-F02` Request date: value `filters.date` → `sourceAuditEvents` `sourceAuditEvents`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `SOURCEAUDIT-F03` Rights status: value `source.rightsStatus` → `sourceAuditEvents` `sourceAuditEvents`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.
- `SOURCEAUDIT-CTA` Primary Button: value `ui.primaryAction` → `openAuditEvent` `sourceAuditEvents`; assert type, errors, disabled/loading state, no restricted data. Source is V5.4 **proposed** binding.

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
