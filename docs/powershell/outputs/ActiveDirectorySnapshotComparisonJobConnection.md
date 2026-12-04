### ActiveDirectorySnapshotComparisonJobConnection
Paginated list of ActiveDirectorySnapshotComparisonJob objects. Each page of the results includes at most 1000 entries. Query the `pageInfo.hasNextPage` field to know whether all objects were returned.

- edges: list of ActiveDirectorySnapshotComparisonJobEdges
  - List of ActiveDirectorySnapshotComparisonJob objects with additional pagination information. Use `nodes` if per-object cursors are not needed.
- nodes: list of ActiveDirectorySnapshotComparisonJobs
  - List of ActiveDirectorySnapshotComparisonJob objects.
- pageInfo: PageInfo
  - General information about this result page.
- count: System.Int32
  - Total number of ActiveDirectorySnapshotComparisonJob objects matching the request arguments.
- completedCount: System.Int64
  - Number of COMPLETED comparison jobs across the post-filter result set,
not just this page.
- inProgressCount: System.Int64
  - Number of IN_PROGRESS comparison jobs across the post-filter result set.
- failedCount: System.Int64
  - Number of FAILED comparison jobs across the post-filter result set.
