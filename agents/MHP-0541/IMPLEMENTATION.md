# One-commit implementation recipe for MHP-0541

**Stop if a prerequisite is unimplemented.** Confirm repo paths, find project code conventions, and read `CONTRACTS.md` first.

1. Locate the real web and mobile feature modules and API schema. If paths differ, record approved mappings; do not create duplicate apps.
2. Implement or test the backend DTO/resolver *only if this story owns that contract*. Enforce role, ownership, rate limits, source rights and nullability at the service boundary.
3. Generate client types from the approved GraphQL schema (or exact API contract); avoid `any` or manual stringly typed access.
4. Create one typed React Native screen/view-model and one web binding, using the approved tokens and wireframes; both use the same backend variables.
5. Bind each ID in `FIELD_BINDINGS.csv`; for an input, update controlled state; for server output, render only returned values; for navigation, pass typed validated params.
6. Connect the CTA to the documented action; disable duplicate submit, validate before calling, handle server-side field errors, emit no PII into analytics.
7. Show loading/empty/error/offline/denied/premium-locked/source-unavailable states. Preserve privacy and source limitations.
8. Run targeted contract tests and 390px/1440px screenshots; write evidence, change list and rollback in the PR.

## Pseudocode
```typescript
const variables = parseScreenInputs(formState, selectedGeo, params);
const result = await typedGraphQLClient.execute(operation, variables, {signal});
if (result.errors?.length) return mapApiErrorToAccessibleUi(result.errors);
const model = mapResponseToViewModel(result.data); // null/coverage aware
renderScreen(model); // design tokens only; no fake price or trust badge
```

## Blockers and rollback
- Block if upstream tests/contracts absent, if local storage of sensitive data is undefined, or if official-source rights are unapproved.
- Rollback: revert only scoped module and API contract changes; retain audit trail and avoid destructive schema rollback without DBA review.
