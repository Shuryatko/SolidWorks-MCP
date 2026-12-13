# AUD-001 — Security review status

Date: 2026-12-13. Scope: upstream code baseline `fd03a7f78eba1071eb5b60ce809811db99a8137e`. Status: **in progress; not approved for confidential or remote use**.

## Evidence and limitations

- Git tree inventory: 233 tracked blobs at baseline, all regular mode 100644; no tracked executable/library/package archives or dependency lock files identified by filename checks. This does not cover history, ignored files, installed dependencies, or published artifacts.
- Read-only source inspection via GitHub: build props/targets, Core and Server project files, global.json, CI workflow, installer, repository guard, test client, security policy, notices, server entry point/setup, options, toolset filters and initialization instructions. Selected document/open/session/simulation code paths were inspected. Prior review covered PathPolicy, AutomationService, NativeMethods and SKILL.md in part.
- Operator-reported NuGet scan including transitive packages: no known vulnerable packages returned by configured sources. Keyword scans and point-in-time TCP/UDP snapshots did not identify obvious direct exfiltration; not continuous monitoring or proof of absence.
- No code executed by this review. No malicious instructions identified in the inspected initialization instructions. No full source or binary attestation yet.

## Findings and follow-up

| Area | Status | Follow-up |
|---|---|---|
| File access boundaries | Hardening required | #4, #5, #6 |
| Arbitrary VBA capability | Explicit opt-in guarded in service; full catalog still advertises it | #7 |
| Human approval and backup guarantees | Need fail-closed enforcement and regression tests | #10 |
| Client output sensitivity | Metadata, paths, geometry and images can leave the host via client | #8, #9 |
| Build and supply chain | CI has contents: read; action references are mutable major tags; dependency locks absent from baseline inventory | #14, #16 |
| Installer/application control | Installer documents alternate dotnet host and rebuild behavior after application-control rejection; do not use these to bypass policy | #16 |
| Test client | Inherits parent environment and starts configured executable; isolate and minimize environment | #15, #16 |
| Native interop | Examined declarations are consistent with window/dialog and COM work; call-site coverage still required | #2 |
| Registry | Examined SimulationService registry lookup reads local SOLIDWORKS install location | #2 |

Potentially exploitable findings should be handled privately under SECURITY.md; public records intentionally omit reproduction and workstation details.

## Completion checklist

- [x] Pin baseline and inventory current tracked tree.
- [x] Initial review of build/CI/installer and initialization instruction surface.
- [x] Record operator's preliminary dependency scan and runtime snapshot.
- [ ] Inspect remaining agent documentation, tool descriptions, output/error transformations and every service call path.
- [ ] Review repository history, upstream differences, ignored/untracked artifacts and dependency provenance; generate and verify dependency locks in an isolated environment.
- [ ] Review native call sites, file/document ownership, backup/rollback and preferences recovery; report sensitive findings privately.
- [ ] Inspect test scripts and fixtures before executing them.
- [ ] Verify hashes and provenance of local published binaries, including local vendor interop dependencies.
- [ ] Run isolated runtime tests with synthetic CAD data, monitor file/registry/process/network activity including child and COM host processes; record redacted evidence.
- [ ] Independent review, resolve or explicitly accept residual risks, and record release decision.

## Release gate

Keep Issue #2 open. Do not authorize confidential models, public remote MCP, or application-control bypasses based on preliminary results. No runtime changes are included in this report.

## Local artifact evidence (operator-reported)

- Local source checkout clean on main at `f2ffaa0bbd15541288d6951beafba3f8fb6f9e11`; source and upstream remotes match the intended repositories. This is checkout evidence, not proof of the installed binary's build revision.
- SHA-256 inventory captured for 41 published files. Keep the full manifest privately and compare against a separately reviewed clean build and verified package contents; hashes alone do not establish provenance.
- Authenticode output: 32 of 37 EXE/DLL entries Valid (Microsoft signers), five NotSigned (two MCP SDK assemblies and three project-built binaries). No invalid signatures reported. Unsigned status alone does not establish maliciousness or authenticity.
- Defender custom scan command returned without a displayed error; detection results and scan completion event still need verification.
- Outbound firewall rule is persistent and bound to the intended executable (operator-reported); effective enforcement and runtime activity still need verification.
