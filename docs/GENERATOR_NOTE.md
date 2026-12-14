# Maintaining the planning bundle

`backlog/MASTER_ISSUES.csv` is the sole editable issue source. The earlier snapshot generator is retired; do not regenerate historical packages over this folder.

Run `python scripts/validate_project.py` from the project root. It validates the current planning graph, capsule paths, wireframes and bindings, then refreshes the story/task/epic views, epic diagram and static validation report inside this folder. It does not write application code, approve gates, resolve human decisions or recreate the original package.

Preserve a backup before structural edits. Reconcile actual code paths and contracts with the implementation checkout before selecting any READY story.
