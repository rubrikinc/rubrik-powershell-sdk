### DevOpsObjectWithClosestSnapshotConnection
Paginated list of DevOpsObjectWithClosestSnapshot objects. Each page of the results includes at most 1000 entries. Query the `pageInfo.hasNextPage` field to know whether all objects were returned.

- edges: list of DevOpsObjectWithClosestSnapshotEdges
  - List of DevOpsObjectWithClosestSnapshot objects with additional pagination information. Use `nodes` if per-object cursors are not needed.
- nodes: list of DevOpsObjectWithClosestSnapshots
  - List of DevOpsObjectWithClosestSnapshot objects.
- pageInfo: PageInfo
  - General information about this result page.
- count: System.Int32
  - Total number of DevOpsObjectWithClosestSnapshot objects matching the request arguments.
