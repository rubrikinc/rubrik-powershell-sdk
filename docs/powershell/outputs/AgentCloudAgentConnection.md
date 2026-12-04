### AgentCloudAgentConnection
Paginated list of AgentCloudAgent objects. Each page of the results includes at most 1000 entries. Query the `pageInfo.hasNextPage` field to know whether all objects were returned.

- edges: list of AgentCloudAgentEdges
  - List of AgentCloudAgent objects with additional pagination information. Use `nodes` if per-object cursors are not needed.
- nodes: list of AgentCloudAgents
  - List of AgentCloudAgent objects.
- pageInfo: PageInfo
  - General information about this result page.
- count: System.Int32
  - Total number of AgentCloudAgent objects matching the request arguments.
