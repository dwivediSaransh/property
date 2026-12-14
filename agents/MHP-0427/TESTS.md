# Test matrix — MHP-0427

| Test | Given | When | Expected |
|---|---|---|---|
| UT1 positive | Synthetic authorized case, prerequisites Done | Execute Define independent verification policy and public claim taxonomy | No listing, seller, or buyer step requires ownership/title documents; NotAssessed is the default; legal clean/no litigation never inferred. |
| NEG1 missing | Missing deed/source/parcel record | Run | Return NotAssessed/Unavailable, never verified/clear title |
| NEG2 mismatch | Different survey or society/deed identity | Reconcile | Inconclusive or Discrepancy and reviewer queue |
| AUTH1 | Guest or seller attempts staff evidence mutation | Execute | 403/no data leakage + audit |
| PRIV1 | Public viewer accesses raw party names/phone/document | Query | Redact or 403 |
| RIGHTS1 | Source commercial reuse flag unknown/denied | Export/analytics | Block without fallback scraping |
| UX1 | Seller supplies no legal documents | Save draft | Success if business/consent fields valid; no user upload prompt |
| QA1 | Evidence lacking reviewer/date/scope | Publish checked badge | Denied, return NotAssessed/Inconclusive |

Story-specific acceptance: No listing, seller, or buyer step requires ownership/title documents; NotAssessed is the default; legal clean/no litigation never inferred. | Unauthorized staff/public access is denied and audited. | No seller/buyer document upload may be required.

Required proof: commit SHA, command/output, failing and passing test ids, manual screenshots when UI involved, reviewer approval and open blockers. All test cases **planned, not executed**.
