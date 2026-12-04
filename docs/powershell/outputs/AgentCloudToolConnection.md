### AgentCloudToolConnection
Paginated list of AgentCloudTool objects. Each page of the results includes at most 1000 entries. Query the `pageInfo.hasNextPage` field to know whether all objects were returned.

- edges: list of AgentCloudToolEdges
  - List of AgentCloudTool objects with additional pagination information. Use `nodes` if per-object cursors are not needed.
- nodes: list of AgentCloudTools
  - List of AgentCloudTool objects.
- pageInfo: PageInfo
  - General information about this result page.
- count: System.Int32
  - Total number of AgentCloudTool objects matching the request arguments.
