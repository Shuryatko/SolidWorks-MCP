# Security policy

solidworks-mcp runs locally and drives the user's SOLIDWORKS with the user's rights. The main risks are:
- **Prompt injection.** Text from models, properties, file names or the web can steer an agent. The MCP server disables arbitrary VBA.
- **Destructive file or document operations.** The server checks document ownership and authorizes explicit destinations against
  local write roots. See [the write policy and its limits](docs/security/SEC-001-write-roots.md).

Please report vulnerabilities privately through GitHub's "Report a vulnerability" (Security tab) rather than in a
public issue. Include the server version, the SOLIDWORKS version and a minimal reproduction. Expect a reply within a
week.

The server makes no network connections of its own and collects no telemetry.
