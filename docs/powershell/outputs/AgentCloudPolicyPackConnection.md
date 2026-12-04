### AgentCloudPolicyPackConnection
Paginated list of AgentCloudPolicyPack objects. Each page of the results includes at most 1000 entries. Query the `pageInfo.hasNextPage` field to know whether all objects were returned.

- edges: list of AgentCloudPolicyPackEdges
  - List of AgentCloudPolicyPack objects with additional pagination information. Use `nodes` if per-object cursors are not needed.
- nodes: list of AgentCloudPolicyPacks
  - List of AgentCloudPolicyPack objects.
- pageInfo: PageInfo
  - General information about this result page.
- count: System.Int32
  - Total number of AgentCloudPolicyPack objects matching the request arguments.
