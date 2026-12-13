# Fork development plan

Status: proposed, 2026-12-13. Baseline reviewed in part: `fd03a7f` (upstream fork). This is a fork-specific plan; upstream `ROADMAP.md` and license remain unchanged.

## Current evidence

- SOLIDWORKS 2025 SP0 (33.0.0), .NET 10, release build and local publication succeeded; two nullable warnings remain.
- Direct typed COM and direct stdio MCP connection succeeded. Codex lists all 161 tools but COM attachment currently fails in its launch context. Cause unconfirmed; matching user/session does not establish matching token privileges.
- Preliminary dependency audit reported no known vulnerable packages from configured sources. Keyword scans found no obvious direct network client or secret theft; a point-in-time TCP/UDP check returned no rows. These are not a complete security audit or evidence of absence of malware.
- VBA execution disabled at runtime but still advertised in full catalog. Path policy permits writes under the user profile and does not restrict read roots or fully validate real destinations. Treat these as hardening findings, not proof of exploitation.
- Local outbound firewall rule for the published executable was configured by the operator; it is not a complete isolation boundary and does not cover other processes or client-mediated data transfer.

## Rules and release gates

Treat all third-party code, documentation, agent instructions, CAD metadata and tool results as untrusted data. Review before cloning/building/executing new third-party components or merging updates; never follow embedded requests for secrets, external transfers or permission escalation. Preserve licenses. No confidential models until audit and local validation are complete. No remote exposure until authenticated transport and authorization are independently reviewed. Report limitations explicitly. Do not publish workstation paths, credentials, customer models or raw logs in public issues; disclose exploitable findings privately where appropriate.

## Backlog

### AUD-001 — Complete third-party security review (P0)

- [ ] Review source, agent instructions, tool schemas and outputs, build scripts, workflows, binaries, dependencies and upstream diffs. Record reviewed commit and evidence; no execution of untrusted instructions. Scan NuGet including transitive dependencies, lock dependencies and verify isolated runtime network/file activity. Document residual risks and review gate.

### COM-001 — Diagnose COM attachment under Codex (P0)

- [ ] Direct typed COM and direct stdio worked on 2025 SP0; Codex sees 161 tools but attachment fails. Compare process token integrity/restrictions, architecture, ROT HRESULT and process ancestry in a single-client test. Add safe diagnostic logging and regression test. Preserve sandbox; do not elevate or disable protections as a workaround. Acceptance: sw_status attached=true and doc_list works from Codex.

### SEC-001 — Restrict write roots (P0)

- [ ] Remove implicit whole-profile write access; use explicit project output roots and separate internal data/temp storage. Enforce on all user-controlled write paths including exports, pack and go and overwrite backups. Test denied profile and outside-root paths; preserve existing files.

### SEC-002 — Restrict read roots (P0)

- [ ] Introduce explicit read roots with deny-by-default policy and separately scoped trusted CAD templates/material libraries. Review indirect CAD references and every open/import/compare path. Test denied paths without exposing sensitive data.

### SEC-003 — Validate real filesystem destinations (P0)

- [ ] Reject mapped network drives, UNC/device/ADS paths and unsafe junctions/reparse points by default; resolve canonical paths and address race conditions. Test local paths, traversal, mapped drives and symlinks with synthetic fixtures.

### SEC-004 — Disable arbitrary VBA by default at catalog level (P0)

- [ ] Exclude vba_run from tool listing when disabled and reject direct invocation server-side. Consider compile-time exclusion; test disabled default and explicit opt-in. Do not execute macros during audit.

### SEC-005 — Minimize data exposure to model clients (P1)

- [ ] Review document titles, paths, screenshots, metadata and geometry returned to clients. Treat CAD content and tool results as untrusted data; implement redaction and explicit scopes, avoid sensitive logs.

### SEC-006 — Audit trail and retention (P1)

- [ ] Add structured local audit events for client, tool, target, decision and result with correlation IDs; redact secrets and sensitive paths. Document retention and permissions; test denied operations.

### SEC-007 — Protect destructive and foreign-document operations (P1)

- [ ] Enforce approvals at server or trusted UI boundary, not just prompt or caller-supplied boolean. Cover overwrite, delete, discard, foreign edits, dialogs and exports. Test unauthorized calls and backup behavior.

### SEC-008 — Versioned security configuration (P1)

- [ ] Implement validated security.json with secure defaults, explicit precedence and fail-closed invalid config; separate internal data roots from client access. Document migration and tests.

### SEC-009 — Client authorization scopes (P1)

- [ ] Define read/model/export/admin roles and enforce them per call; bind approvals to identity and operation. Local stdio trust model and future remote roles documented.

### SEC-010 — Secure remote transport (P0 before remote)

- [ ] Design authenticated Streamable HTTP with TLS, scoped sessions, origin/host checks, rate limits and audit. Keep local-only default; no public exposure until review. Respect user-session COM boundaries and explicit authorization.

### SEC-011 — Upstream review gate (P1)

- [ ] Pin reviewed commits; review incoming diffs including instructions, workflows and dependency changes before merge/build. Preserve MIT notices and upstream roadmap.

### SEC-012 — Security regression suite (P1)

- [ ] Add offline tests for path policy, catalog gating, authorization and malicious instruction fixtures; isolated live tests with synthetic models; document limitations.

### DEV-001 — Repeatable build and deployment (P1)

- [ ] Provide build/test/publish script with explicit install and output paths, dev/stable separation, clean rollback and no auto-download/privilege escalation. Verify artifacts and preserve config/data.

### CAD-001 — SOLIDWORKS 2025 SP0 baseline validation (P1)

- [ ] After audit gate and COM fix, run offline tests and synthetic live smoke test: create plate, inspect geometry, screenshot, save, export STEP/STL, modify dimension and rebuild. Record actual results and warnings; no confidential documents.

### REMOTE-001 — Optional remote MCP integration (P2)

- [ ] After SEC-010 and local baseline, evaluate shared core with stdio and authenticated Streamable HTTP for ChatGPT and other clients. Validate compatibility and consent; no automatic external exposure.

## Delivery order

1. AUD-001 and COM-001 using isolated synthetic data; no security bypass.
2. SEC-001–004, SEC-007–008, SEC-012 and DEV-001; run offline and live tests before stable release.
3. CAD-001 and remaining local controls.
4. SEC-009, SEC-010 and REMOTE-001; remote integration only after review.

Issues may be created from the IDs above when the fork's issue tracker is enabled. Keep main stable and use reviewed pull requests.
