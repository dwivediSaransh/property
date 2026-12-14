# Freshers and small-context agent launch instructions

1. Read root `AGENTS.md` once; for a single story load five files only: `README.md`, `CONTEXT.md`, `IMPLEMENTATION.md`, `TESTS.md` inside that story's agent directory plus `stories/<ID>.md`.
2. Verify predecessor Done and human gate Approved from CSV. Do not start if either is missing.
3. Inspect actual local repository branch+HEAD and expected files before editing. Planned paths are not an assertion of reality.
4. Implement one bounded file/contract and its nearest unit test, 55 minutes maximum; use generated GraphQL DTOs, not guessed endpoints.
5. Return evidence in root `AGENTS.md` YAML format. `Not Run` is valid when tooling is absent, but story cannot be Done.
6. Start with `MHP-0001` as a planning task only; data rights and technical execution remain gated.
