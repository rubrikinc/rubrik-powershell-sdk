### SnapshotSummaryByObjectAndLocationConnection
Paginated list of SnapshotSummaryByObjectAndLocation objects. Each page of the results includes at most 1000 entries. Query the `pageInfo.hasNextPage` field to know whether all objects were returned.

- edges: list of SnapshotSummaryByObjectAndLocationEdges
  - List of SnapshotSummaryByObjectAndLocation objects with additional pagination information. Use `nodes` if per-object cursors are not needed.
- nodes: list of SnapshotSummaryByObjectAndLocations
  - List of SnapshotSummaryByObjectAndLocation objects.
- pageInfo: PageInfo
  - General information about this result page.
