# Test matrix — MHP-0438

| Test | Given | When | Expected |
|---|---|---|---|
| UT1 positive | Synthetic authorized case, prerequisites Done | Execute Expose consumer-facing checked/not-checked findings | No claims of guaranteed title/no litigation; guest never receives parties/identifiers; stale review prominently labeled. |
| NEG1 missing | Missing deed/source/parcel record | Run | Return NotAssessed/Unavailable, never verified/clear title |
| NEG2 mismatch | Different survey or society/deed identity | Reconcile | Inconclusive or Discrepancy and reviewer queue |
| AUTH1 | Guest or seller attempts staff evidence mutation | Execute | 403/no data leakage + audit |
| PRIV1 | Public viewer accesses raw party names/phone/document | Query | Redact or 403 |
| RIGHTS1 | Source commercial reuse flag unknown/denied | Export/analytics | Block without fallback scraping |
| UX1 | Seller supplies no legal documents | Save draft | Success if business/consent fields valid; no user upload prompt |
| QA1 | Evidence lacking reviewer/date/scope | Publish checked badge | Denied, return NotAssessed/Inconclusive |

Story-specific acceptance: No claims of guaranteed title/no litigation; guest never receives parties/identifiers; stale review prominently labeled. | Unauthorized staff/public access is denied and audited. | No seller/buyer document upload may be required.

Required proof: commit SHA, command/output, failing and passing test ids, manual screenshots when UI involved, reviewer approval and open blockers. All test cases **planned, not executed**.
