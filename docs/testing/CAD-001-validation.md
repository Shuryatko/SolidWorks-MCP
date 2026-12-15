# CAD-001 — SOLIDWORKS 2025 SP0 baseline validation

## Scope and provenance

Operator-reported Windows tests, 2026-12-14–15. SOLIDWORKS 2025 Premium SP0 revision 33.0.0; MCP 0.1.0 diagnostic build from ef21f86 (merged in #20). .NET SDK 10.0.405; Release Core/Server builds succeeded, 272/272 offline tests passed. No independent rerun by report author. Synthetic data only; no raw logs, private paths or CAD binaries published. The full audit gate (#2) remains open: this was limited local smoke testing, not production acceptance.

## Connection

Direct stdio, Codex CLI, VS Code and Desktop: successful attachment and document listing. Same MCP process survived manual CAD shutdown, RPC_S_SERVER_UNAVAILABLE, detach, ROT MK_E_UNAVAILABLE, NOT_CONNECTED with launch disabled, then manual CAD restart and successful attachment. Original failure not reproduced; root cause and Debug-off comparison remain open in #3. VBA disabled.

## Synthetic part

100 × 60 × 8 mm rounded rectangular plate centered on sketch origin, R5 corners, central Ø20 and four Ø6.5 through holes at (±40, ±20) mm. One solid, 15 faces, 34 edges, volume 44253.186 mm³, zero geometry faults. Two extrusions (base and cut). Initially underdefined sketches, subsequently fully defined using 23 relations, 11 added dimensions and six equations; 12 total dimensions, eight tree elements.

Thickness-only changes 8 → 10 → 12 → 8 mm produced 44253.186, 55316.483, 66379.779 and 44253.186 mm³. All rebuilds succeeded, holes remained through.

| Configuration (mm) | Radius | Holes | Fastener centers | Volume (mm³) |
|---|---:|---|---|---:|
| 100×60×8 | 5 | 20 / 6.5 | ±40, ±20 | 44253.186 |
| 120×80×8 | 5 | 20 / 6.5 | ±50, ±30 | 73053.186 |
| 150×100×10 | 8 | 30 / 8 | ±60, ±35 | 140371.417 |
| Return to baseline | 5 | 20 / 6.5 | ±40, ±20 | 44253.186 |

Both sketches remained fully defined; all rebuilds passed, one solid, five through holes, zero faults. Final measured geometry, dimensions, equations and tree matched baseline.

## Ownership and files

After workstation restart an existing document was foreign. Operator explicitly authorized adoption of the synthetic part only; MCP reported successful backup and adopted status. Backup contents were not independently verified. This is not proof of fail-closed authorization (#10).

All reported export/save operations used overwrite=false; existing adopted document remained dirty and unchanged, native save produced a copy. No collision/denial regression suite was run.

| Artifact | Bytes | Result |
|---|---:|---|
| SLDPRT | 96143 | Save copy, reopen read-only under distinct filename |
| STEP AP203 | 52622 | CONFIG_CONTROL_DESIGN; import exact measured volume and extents |
| STEP AP214 | 50142 | AUTOMOTIVE_DESIGN; import exact measured volume and extents |
| STL binary | 89284 | 1784 triangles; imported one faceted solid, zero reported faults |
| PNG | 74131 | 1200×603; file and chat screenshot successful |

Operator independently enumerated all five files and SHA256 hashes, verified both STEP schemas. Native copy was duplicated without overwrite under distinct filename, SHA256 identical, reopened read-only: 12 dimensions, six equations, two fully defined sketches, eight tree elements, 15 faces/34 edges and volume matched original; no defects. Original remained dirty, copy clean. Same-name open originally returned IO_ERROR; no original changes discarded.

Both STEP imports had Imported1, one solid, five through holes, R5 corners, zero faults. STL extents 100.000001 × 59.999999 × 8 mm, volume 44256.947 mm³ (+3.761 mm³, ~0.0085%); 1784 faces, 2676 edges. Imported bounding-box minimum at origin; translation source not established.

## Findings and follow-up

- #21: AP203 import reported Double 2 changed from 5.6198612293086384E-05 to 0.0002403846153846154 without restoration. Export diagnostics suggest STL chordal deviation in meters; vendor enum mapping and current value not independently verified. No manual preference reset performed.
- #22: AP242 request produced AP203; MCP returned NOT_SUPPORTED and reported deleting mismatched output. AP203/AP214 succeeded.
- #23: explicit 10mm equation syntax twice returned FEATURE_FAILED; bare numbers worked in MMGS with warnings, measured offsets verified.
- #24: AP214 import returned DIALOG_BLOCKING for progress window; later status and inspection confirmed completion.
- #25: STL coordinate-origin behavior needs investigation.
- #26: requested STL deviation 0.01 mm, effective 0.010008 mm, angle 5 degrees; warning reported.
- #27: scoped preference diagnostics not available.
- Initial PNG write returned INVALID_ARGUMENT; later designated output directory worked. Cause unconfirmed; do not weaken policy (#4/#6).
- Initial underdefined sketches were successfully parameterized; not established as a defect.
- No full security regression, production data, remote access, assemblies, drawings or simulation validation. #2, #3 and security tasks remain open. Local baseline evidence is complete for the tested scenarios; formal audit-gated acceptance remains pending.

## Next steps

SEC-001 (#4), then read roots (#5), real destination validation (#6), VBA catalog gating (#7), trusted approval/backup (#10), and preference restoration (#21). Do not expose remote service or use confidential models before security gate.
