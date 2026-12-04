### AgentCloudTool
A tool discovered in the account.

- id: System.String
  - ID of the tool: 64 lowercase hexadecimal characters. Opaque, and not the
same across accounts.
- name: System.String
  - Name of the tool.
- description: System.String
  - Description of the tool.
- status: AgentCloudAuthorizationStatus
  - Authorization status of the tool.
- application: AgentCloudApplicationRef
  - The application the tool belongs to.
- mcpServer: AgentCloudMcpServerRef
  - The MCP server that provides the tool, for an MCP tool.
- discoveredAt: DateTime
  - When the tool was first discovered.
- lastUsedAt: DateTime
  - When the tool was last used.
