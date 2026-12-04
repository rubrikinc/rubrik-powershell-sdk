### OrgEntityConnection
Paginated list of OrgEntity objects. Each page of the results includes at most 1000 entries. Query the `pageInfo.hasNextPage` field to know whether all objects were returned.

- edges: list of OrgEntityEdges
  - List of OrgEntity objects with additional pagination information. Use `nodes` if per-object cursors are not needed.
- nodes: list of OrgEntitys
  - List of OrgEntity objects.
- pageInfo: PageInfo
  - General information about this result page.
- count: System.Int32
  - Total number of OrgEntity objects matching the request arguments.
