### ActiveDirectorySnapshotDiffObjectConnection
Paginated list of ActiveDirectorySnapshotDiffObject objects. Each page of the results includes at most 1000 entries. Query the `pageInfo.hasNextPage` field to know whether all objects were returned.

- edges: list of ActiveDirectorySnapshotDiffObjectEdges
  - List of ActiveDirectorySnapshotDiffObject objects with additional pagination information. Use `nodes` if per-object cursors are not needed.
- nodes: list of ActiveDirectorySnapshotDiffObjects
  - List of ActiveDirectorySnapshotDiffObject objects.
- pageInfo: PageInfo
  - General information about this result page.
- count: System.Int32
  - Total number of ActiveDirectorySnapshotDiffObject objects matching the request arguments.
