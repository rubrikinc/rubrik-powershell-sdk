### PowerPlatformAppConnection
Paginated list of PowerPlatformApp objects. Each page of the results includes at most 1000 entries. Query the `pageInfo.hasNextPage` field to know whether all objects were returned.

- edges: list of PowerPlatformAppEdges
  - List of PowerPlatformApp objects with additional pagination information. Use `nodes` if per-object cursors are not needed.
- nodes: list of PowerPlatformApps
  - List of PowerPlatformApp objects.
- pageInfo: PageInfo
  - General information about this result page.
- count: System.Int32
  - Total number of PowerPlatformApp objects matching the request arguments.
