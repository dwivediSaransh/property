# Adoption guide

Use `../backlog/MASTER_ISSUES.csv` as the sole editable issue source. It consolidates the supplied version 5 revisions through 5.5 and preserves every issue ID, implementation status and hard dependency. Earlier cumulative snapshots have been removed from the active folder.

Read `PROJECT_PLAN.md`, `PRODUCT_REQUIREMENTS.md`, `INDEPENDENT_VERIFICATION.md` and `../AGENTS.md`. Never require customer title/property/identity uploads for listing, search or inquiry. Staff research requires lawful access and approved operations; use synthetic records before rights approval.

Run `python scripts/validate_project.py` from the project root after changes. It regenerates the complete story/task/epic views and dependency diagram and checks their integrity. For implementation, reconcile the actual code checkout and contracts, select one approved READY story and read only its matching capsule plus two relevant upstream contracts. Proposed paths and scenario catalogs do not prove implementation.

Consult `CONSOLIDATION_REVIEW.md` and `../validation/FILE_CHANGES.csv` for filename migration and rollback. Version metadata remains inside documents; current filenames are unversioned.
