# V5.1 — Independent government-record and on-site verification PRD

**Status:** Planning-only amendment; no live-source rights, app implementation, field operations, or legal opinions have been approved.

## Non-negotiable product change
Buyers and sellers will not be required to upload 7/12, 8A, mutation, property card, title chain, deeds, litigation records, or identity/title papers for listing, search, or inquiry. Seller may provide location, approximate area, price, role declaration and explicit contact consent; images are optional. Research remains platform-owned.

## Workflows
### Seller creates listing (free, zero-doc)
Role self-declaration → locality / society / Survey-Gat-CTS if known → category-specific details → optional property photos → review contact consent → moderation → published as **Not Independently Assessed** until staff findings published. Platform cannot promise seller legally owns it solely due to self-declaration. Fraud report and takedown remain available.

### Staff independent research
Create case → identity resolution (society/building/parcel with confidence) → check source rights → manually use official RoR/registration/RERA/court services under permitted conditions → capture source reference, timestamp, source scope and findings → reconcile records → trigger lawful optional physical inspection if valuable → second reviewer QA → redact PII → publish itemized findings and follow-up date.

### Physical visit (optional)
Assign inspector, schedule and confirm consent/permission when entering private premises, safety check, GPS accuracy, observed facts, photos only when lawful, offline encrypted app, QA. Field visit does not verify title, boundaries or absence of litigation. Reject unauthorized entry and non-consensual occupant images.

### Society and price intelligence
Staff or approved provider retrieves relevant registered-document information only where lawful. Match registration to property with confidence; separately derive society/BHK from reliable secondary sources; reject inconsistent area basis; compare asking vs registered consideration vs ASR separately. No comprehensive history claim until source and period coverage tested. Paid reporting requires commercial rights and adequate sample; otherwise display Unavailable.

## Public status contract
`NotAssessed` | `InProgress` | `RecordMatched` | `Discrepancy` | `Inconclusive` | `Unavailable` | `ReviewerApprovedScope`. Each dimension is independent (`sellerDeclaration`, `parcelIdentity`, `RoR`, `deedChain`, `courtSearch`, `fieldInspection`, `professionalOpinion`). Public response should include `checkedAt`, `sourceCategory`, `scope`, `confidence`, `limitations`, and `nextReviewAt` where available. No Boolean `titleClear` or `noLitigation` on generic self-serve flow.

## Product launch positioning
- Free: seller/buyer discovery, opt-in contact, listings, clear 'not checked' badge.
- Research-supported: platform-completed records review for selected pilot properties, with visible evidence scope. Staff operations capacity is a hard rollout constraint.
- Paid intelligence: registered sale-price comparables and heat maps only in licensed, sufficiently covered areas. Bulk public registry access is NOT assumed.

## Source limitations
Maharashtra Mahabhumi digitally signed records can be obtained through approved user flows, but portal warns against unauthorized copying or selling. Public portals are not automatically a permitted bulk API. eCourts name/case searches are incomplete for a property, so 'no case found' is not no litigation. IGR recorded consideration is not a guarantee of full economic sale consideration. Visits confirm physical observations only.

## Deployment gates (all unapproved)
1. Counsel approves rights/retention/republishing and privacy notices; resolve each portal/provider use case.
2. Reviewer staffing and field inspection SOP, safe access and third-party liability coverage approved.
3. Staff RBAC, audit, encryption, PII redaction, evidence retention tested.
4. Research method and accuracy audited on consented synthetic/pilot cases.
5. Buyer-facing text reviewed for misleading 'verified title' or 'litigation-free' claims.
6. Paid analytics separately gated on licensed transactional data, match coverage, sample safety and app-store billing compliance.
