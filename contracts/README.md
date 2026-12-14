# V5.4 binding contracts

- `Screen_API_Contracts.csv`: 49 screens and primary data/CTA operations.
- `UI_API_Field_Bindings.csv`: 369 actual V5.3 element IDs mapped to state, operation, role, resolver and test case.
- `screens/*.json`: one full schema/field contract per wireframe, exactly matching source IDs.
- `fixtures/*.json`: synthetic success/empty/denied/premium/error cases; **not live API responses**.
- `graphql/schema_foundation.graphql`: proposed common schema for the most critical vertical slices.
- `graphql/operations/*.graphql`: typed reference client operations.
- Actual API schema/provider DTOs still need repo reconciliation before implementation. Screen operation catalog includes 49 PROPOSED operations; not all appear in the minimal illustrative `.graphql` schema file yet.

Two-way wiring means query outputs reach screen elements and user input/mutations reach the resolver service and database. Access control never depends on hiding the control.
