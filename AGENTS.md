> Reference snapshot retained after Property SaaS onboarding on 3 November 2026. The active canonical backlog is `C:/Projects/Coefficiant/apps/property/backlog/MASTER_ISSUES.csv`. Current build paths, automation and delivery rules are in `C:/Projects/Coefficiant/apps/property/docs/BUILD_PLAN.md` and that app's `AGENTS.md`. Do not edit this snapshot as a live ledger.

# Agent operating rules

Version 5 consolidated planning policy. This document incorporates the supplied 5.1 safeguards and the latest 5.5 execution capsules.

## Source of truth and authorization

`backlog/MASTER_ISSUES.csv` is the sole editable issue source. The story/task/epic CSVs are generated views. `backlog/DEPENDENCIES.csv` must match the master hard dependencies. `docs/PROJECT_PLAN.md` controls proposed delivery stages; it does not waive dependency edges or gates.

This is a planning bundle. Select one READY story only after its hard predecessors have reviewed Done evidence and all applicable human source-rights/ops gates are complete. All implementation statuses currently remain Not Started. Dependency ordering, sprint numbers and static checks are never approval.

## Before implementation

1. Check `git status --short`, `git branch --show-current`, `git rev-parse HEAD` and actual repository layout. This planning folder currently has no Git repository; an implementation checkout is required before coding stories.
2. Load only the matching `agents/MHP-XXXX` package and two relevant upstream contracts. Read `AGENT_OPS.md`, `PSEUDOCODE.md`, `TEST_PLAN.md`, `MICROTASKS.md` and `ASSIGNMENT_PROMPT.md` as needed for that story.
3. Reconcile proposed paths/schema with the actual checkout. Confirm reviewed predecessors, named gate approvers, source rights and operational readiness. A blocker means STOP, not guess.
4. Each story must fit within 60 minutes. Split oversized work before implementation. Use only appropriate layers: contract, fixture, service, persistence, typed API, UI, verification, review and handoff.

## Mandatory safeguards

- Never require buyer/seller uploads of title, property or identity documentation for search, listing or inquiry. Seller photos are optional. Role declarations and contact consent do not establish ownership.
- Staff independently check government records using lawful means. Public accessibility does not establish commercial permission. Use synthetic records until official-source rights approval.
- Field inspections are optional, permissioned and limited to observable facts. A visit does not verify title. Zero court matches do not prove no litigation. An RoR alone is not clean title.
- Preserve PII redaction, retention and approved rights; never harvest landholder contact data. Seller introductions require opt-in and appropriate reciprocal consent.
- Registered consideration, advertised asking prices and ASR guidance remain separate. Missing coverage is unavailable, not zero. Suppress unsafe small samples and enforce source rights and entitlements on the server.
- No UI database writes, raw private-record public APIs or unauthorized scraping. Handle denial, empty, unavailable, offline, retry and stale states.

## Evidence and completion

Use `HANDOFF.json` for exact changed paths, branch/SHA, commands, test outputs, blockers, reviewer evidence and rollback. Keep Files Changed and verification fields planning-only until real implementation occurs. Do not mark Done without reviewed evidence. Human gates cannot be self-approved by an agent.

Run `python scripts/validate_project.py` for planning integrity. Static success does not establish runtime QA, source permission or launch readiness.

## Current standalone API source authority

For Property.Api and Property.Api.ContractTests implementation, use the shared canonical Property coordinator and exact admitted scope. The historical planning CSV below is a read-only reference, never a second live implementation ledger. Angular/mobile remain upstream; only the standalone API is implemented here. Read docs/api/AGENTS.md and docs/api/STANDALONE_RUNBOOK.md. Human source-rights, provider and production gates remain unchanged.
