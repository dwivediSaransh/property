# Consolidation and product review record

Reviewed 3 November 2026. Baseline: latest supplied version 5 revision, 5.5. Version information remains in content, with unversioned active paths.

## Changes

- Consolidated root README and agent policies; retained mandatory zero-document, source-rights, PII and human-gate safeguards.
- Replaced earlier cumulative issue snapshots with `backlog/MASTER_ISSUES.csv`; preserved all 1,856 IDs, 588 stories, 1,176 tasks, 92 epics, statuses and 2,819 hard dependency edges. Generated complete type views replace partial ones.
- Renamed versioned documentation/directories and updated literal references throughout retained text. Kept unique methodology, regression, source-rights and provenance artifacts. Repeated per-story contract capsules and semantically separate fixtures remain self-contained rather than breaking story handoffs.
- Replaced obsolete version-specific validators/reports and partial graphs with one current validator/report and epic diagram. Detailed file-level actions and original hashes are in `../validation/FILE_CHANGES.csv`.
- Added `PROJECT_PLAN.md` and gate applicability guidance: staged scope, vertical delivery, role accountability, proposed measures, D01–D08 decisions and rollback. Corrected mandatory seller-evidence language and consent/paid-contact ambiguity in the mobile/web spec.
- Preserved historical sprint/release labels and technical contracts rather than inventing approved schedule/schema changes. The plan explicitly flags state-enum reconciliation and free-only gate-chain conflicts for human resolution.
- Removed 81 superseded files and renamed 31 retained files. Updated 918 original files, including reference replacements and 64 repaired story-link documents; 11 new plan, derived-view and audit files were created. Complete actions are recorded in the file-level log.

## Checks and limits

Initial commands: `git status --short`, `git branch --show-current`, `git rev-parse HEAD`; each returned `fatal: not a git repository (or any of the parent directories): .git`. Layout was checked using `Get-ChildItem -Force` and `rg --files`. No branch or SHA exists in this planning folder. This does not block the authorized document cleanup; it blocks implementation-story execution until a real checkout is supplied.

Run `python scripts/validate_project.py`; exact output and static findings are recorded in `../validation/PROJECT_VALIDATION_REPORT.json`. No application E2E, native build, source/legal approval or operational readiness is claimed. All implementation statuses and human approvals remain pending. D01–D08 describe unresolved product decisions; no blocked implementation work was attempted.

Observed command: `python scripts/validate_project.py` (exit 0).

```text
PASS: 1856 issues; 588 stories; 2819 hard edges; 49 screens; 369 field bindings; 0 errors. Planning integrity only.
```

Independent preservation command: `python C:\Projects\Property-backups\verify_consolidation.py` (exit 0).

```text
PASS: backup comparison, removed snapshot ID retention, rename targets and human approval preservation.
```

`../validation/CONSOLIDATION_CHECKS.json` records the independent backup comparison. Nine epic briefs (EP-83–EP-91) were absent from the supplied baseline and remain an explicit D02 scope-review gap; no briefs or approvals were invented. Repeated contract capsules are retained intentionally so each story package stays self-contained. Separate screen fixtures retain their semantic filenames even where synthetic payload bytes happen to match.

## Rollback

The verified pre-change archive is `C:\Projects\Property-backups\Property-before-consolidation-20261103-005401.zip` (7317 original files; ZIP CRC check passed). It is outside the active project so old versions are not competing documents.

To inspect the original state, extract the archive into a separate empty folder, for example with PowerShell `Expand-Archive -LiteralPath 'C:\Projects\Property-backups\Property-before-consolidation-20261103-005401.zip' -DestinationPath 'C:\Projects\Property-restored'`. For a full rollback, close editors, preserve the consolidated folder separately and replace it with the inspected original extraction. Do not overlay the archive onto the active folder: that would leave newly created files behind. The file-level action log records all original paths and hashes.
