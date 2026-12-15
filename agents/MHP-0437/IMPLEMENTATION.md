# Implementation — MHP-0437

Scope: **Reconcile official records and field observations with two-person QA**

Target proposed path: `src/api/Verification/ResearchReconciliation.cs`

1. Verify hard predecessor contracts: MHP-0432, MHP-0433, MHP-0434, MHP-0436, MHP-0121.
2. Define minimal DTO and validation for: Produce per-check findings and discrepancy queue; require independent reviewer for positive public findings.
3. Validate staff role OR seller declaration/consent context (depending on story). Deny cross-account access.
4. Evaluate source lookup permission and purpose before calling any official portal or persisting evidence. For unavailable rights, use synthetic fixture only.
5. Persist idempotently and audit actor/time/version and source. Default missing information to `NotAssessed` or `Unavailable`.
6. For public read, redact private names, deed parties, seller phones and staff notes. Return source category, scope, checkedAt and limitations.
7. Add nearest unit and integration tests, then produce review evidence.

Pseudo code:
```text
handle(request, actor):
  require authenticated(actor) and authorized(actor, request.propertyId)
  validate(request)  # user-facing listing requires NO legal document attachments
  if request.needsOfficialData and not sourceRights.allowed(request.purpose):
      record Unavailable/Blocked with explanation; return safe response
  record = upsertVersionedEvidenceOrDeclaration(request)
  enforce source provenance and reviewer gates before public 'record reviewed'
  audit(actor, record.version)
  return redactByRole(record, actor)
```

**Out of scope:** bulk portal scraping, captcha bypass, legal title certification, government ownership contact harvesting, payments, statewide completeness guarantee.
