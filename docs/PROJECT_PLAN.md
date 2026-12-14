> Reference snapshot retained after Property SaaS onboarding on 3 November 2026. The active canonical backlog is `C:/Projects/Coefficiant/apps/property/backlog/MASTER_ISSUES.csv`. Current build paths, automation and delivery rules are in `C:/Projects/Coefficiant/apps/property/docs/BUILD_PLAN.md` and that app's `AGENTS.md`. Do not edit this snapshot as a live ledger.

# Project plan

Version 5, consolidated from supplied revision 5.5. PM review: 3 November 2026. Proposed delivery alignment; no human approval or implementation completion is inferred.

## Outcome and pilot boundary

Deliver a consent-based Pune/PCMC marketplace with understandable evidence scope. Add staff research and paid society/land intelligence only when their independent rights, operations and quality requirements are met. Select named pilot localities, one initial property segment and the launch channel through decision D01 before committing capacity. Resale flats are the proposed first segment; land remains a separately validated journey and is not deleted from the backlog.

The latest master contains 92 epics, 588 stories and 1,176 tasks. All 1,856 issues remain Not Started. The backlog is the full product inventory, not a commitment to ship every item in the first pilot. All 588 story estimates are at most 60 minutes; they exclude rollout lead times, human approval queues and unresolved repository reconciliation. No delivery dates or staffing commitments are established by sprint labels.

## Delivery stages and exit evidence

| Stage | Outcome and scope | Accountable role | Exit evidence |
|---|---|---|---|
| Foundation | Approve charter, pilot boundary, real repository/API contracts, identity/consent, privacy, CI and test harness; use synthetic fixtures | Product owner + tech lead | Named decisions; reviewed contracts and schema/state mappings; G00–G03 and applicable design/security approvals; no unresolved prerequisite for selected stories |
| R0 free discovery | Seller draft/publish/withdraw, optional media, moderation, buyer filters/list/detail/save, opt-in inquiry, safe not-assessed states, support and abuse controls | Marketplace product owner | Publish → search → consented inquiry → withdraw E2E; role/ownership denial and PII tests; buyer/seller usability; applicable base gates and scoped human release decision |
| R0.5 identity and intent | Society/locality resolution, map/list where approved, wanted requests, opt-in seller introductions and coverage preview | Discovery lead | Disambiguation and approximate-location tests; consent/unsubscribe/deletion; map terms/quota evidence; G-L1/G-L5/G-L6 as applicable |
| Research pilot | Staff-only lawful record research, independent evidence dimensions, QA/redaction/correction; optional observable-fact visits | Research operations lead | Approved source-specific use; trained reviewers and capacity/SLA; RBAC/audit/redaction tests; reviewed findings with scope/date/limitations; G07/G08 and research approvals |
| R1 paid intelligence | Selected society/BHK or land comparables, eligible deed counts, ASR, privacy-safe heatmaps, entitlement/report delivery | Market intelligence product owner | Source licence, matching and coverage audit; n>=10 and privacy suppression; billing/restore/refund/revocation tests; applicable premium gates and G-L2–G-L4/G-L7/G-L9 |
| GA and expansion | Harden accepted pilot capabilities; release only approved channels and extend geography/classes through repeatable coverage checks | Release owner | Named production GO/NO-GO including G16; security/accessibility/device UAT, backup restore, on-call/support, measured pilot outcomes and rollback proof |

Stages express product outcomes, not automatic execution order. Shared contracts, design, server authorization and regression work must be included before the affected vertical slice is accepted. EP-75–EP-83 design work and EP-84–EP-91 API/mobile integration work support earlier journeys; their late historical sprint labels do not justify implementing an obsolete UI first. Original dependencies and entry gates remain binding.

## Gate alignment without silently changing governance

`governance/stage_gates.csv` owns G00–G16. `governance/PILOT_GATES.csv`, `PREMIUM_GATES.csv` and `validation/UX_Launch_Gates.csv` provide additional scoped checklists, not replacement approvals. `governance/RELEASE_GATE_APPLICABILITY.md` explains the relationship.

The existing G09/G10/G16 chain incorporates research and market dependencies. A free-only public pilot therefore still needs a human-approved scope-specific gate/dependency rebaseline; disabling paid analytics alone does not waive those edges. Until that decision is recorded, no public free launch is authorized. Rights-pending capabilities stay disabled, and internal synthetic planning does not authorize implementation of blocked stories.

## Prioritization and sequencing

1. Resolve the charter, named owners, initial segment/localities/channel and scoped release criteria.
2. Reconcile the real checkout, GraphQL operations, states and planned paths. Retain the existing 2,819 hard edges. Add discovered prerequisites explicitly and rerun validation before scheduling.
3. Deliver one approved buyer/seller vertical slice including shared components, consent, server authorization, empty/error/offline behavior and withdrawal propagation.
4. Test with consented pilot participants and review demand, supply and support load before expanding intent, research or monetization.
5. Activate each paid geography/class only after its rights, coverage, matching, privacy, entitlement and operations evidence passes. Revoke access and invalidate affected caches/reports when rights expire.

`backlog/Dependency_Ordered_Stories.csv` is a triage aid. Select only a story with reviewed Done predecessors, approved entry gates, stable contracts and resolved external prerequisites. Role placeholders are not accepted staffing. Story estimates are not calendar forecasts; estimate a dated plan only after the release subset, critical path, real capacity and approval lead times are known.

## Success measures and release acceptance

Proposed measures below require baseline, target, reporting owner and observation period approval in D07. Missing targets are decision blockers, never invented success claims.

| Measure | Definition | Owner / decision |
|---|---|---|
| Seller activation | Consented moderated published listings / eligible started drafts, segmented by class/locality | Marketplace PM; baseline and target D07 |
| Buyer inquiry conversion | Consented valid inquiries / eligible detail viewers; exclude staff/test traffic | Marketplace PM; D07 |
| Inquiry responsiveness | Seller response rate and median/p90 time for opted-in inquiries | Pilot ops; capacity/target D04/D07 |
| Evidence clarity | Participants correctly distinguish declaration, staff findings and unknowns in task-based usability tests | UX + legal reviewer; protocol/target D07 |
| Research operations | Case turnaround, QA discrepancy/rework rate and correction time within approved capacity | Research lead; SLA and target D04 |
| Paid availability and utility | Covered eligible searches, successful entitled report delivery, refunds and unavailable-data reasons by approved geography/class | Analytics + payments; D05/D06/D07 |
| Safety and reliability | Unauthorized disclosure/entitlement bypass, misleading claims, failed suppression, withdrawal/deletion lag and recovery results | Security + QA; zero unresolved critical safety failures; service targets D07 |

Acceptance requires observed web/native evidence for each channel in scope, synthetic cases before source approvals, positive/negative/denied/unavailable/offline/retry tests, accessibility/Marathi-English review, support/correction and rollback exercises. Planned test catalogs and static validators are not executed product QA.

## Open decisions and risks

| ID | Decision / unresolved risk | Accountable role | Required before |
|---|---|---|---|
| D01 | Named pilot localities, initial property segment, web/native channel and exact R0 feature subset | Product owner | Charter approval and scheduling |
| D02 | Actual implementation checkout, branch/SHA, service/schema/state mapping and contract reconciliation; EP-83–EP-91 have no linked epic briefs in the supplied baseline and need scope review | Tech lead | Any implementation story; affected epic execution |
| D03 | Free-only pilot applicability of G07–G16; any gate/edge change requires explicit reviewed rebaseline | Product + legal + security + release | Free public pilot commitment |
| D04 | Named staffing, research/field permissions, review capacity, SLA, consent and correction/support SOP | Research + pilot ops | Any live research or visit |
| D05 | Source-specific access/commercial/redistribution rights, geography/time coverage and match quality thresholds | Legal + data steward | Live record use or paid figures |
| D06 | Payment provider and native purchase policy, tax/refund/restore and server entitlement design | Payments + legal + release | Purchase CTA or collection |
| D07 | Measured baseline, success targets, measurement consent, support/reliability budget and pilot review window | Product + analytics + SRE | Pilot acceptance and expansion |
| D08 | Full screen UX, brand name/logo and launch-channel accessibility acceptance; palette alone is approved | Product + design + QA | Public channel release |

Use existing `governance/external_blockers.csv` and source-rights registers for detailed evidence; these decisions summarize accountable next actions rather than duplicating approval state. Escalate unresolved decisions at the weekly product/engineering/operations review. No automatic approval on elapsed time.

## Rollback and change control

Revoke feature/source access, invalidate rights-sensitive caches, stop new paid purchases where coverage is invalid, preserve audit evidence and follow approved refund/correction/support procedures. Test operational rollback in the implementation repository before release. For this documentation consolidation, use the separate backup and file-level log in `CONSOLIDATION_REVIEW.md`. No implementation story was selected or advanced by this review.
