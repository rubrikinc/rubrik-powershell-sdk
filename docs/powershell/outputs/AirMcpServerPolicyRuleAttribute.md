### AirMcpServerPolicyRuleAttribute
MCP server attribute type to check against the policy rule.

- digests: AirPolicyStringList
  - Configuration digests of the MCP servers this rule checks for. A tool
call matches when the configuration digest of its resolved MCP server
is in this list.
- names: AirPolicyStringList
  - MCP server names this rule checks for. A tool call matches when the
name of its resolved MCP server is in this list.
- serverStatus: AirMcpServerStatus
  - Authorization status this rule checks for. A tool call matches when
its resolved MCP server has this status.
