### OktaBehaviorDetectionConnection
Paginated list of OktaBehaviorDetection objects. Each page of the results includes at most 1000 entries. Query the `pageInfo.hasNextPage` field to know whether all objects were returned.

- edges: list of OktaBehaviorDetectionEdges
  - List of OktaBehaviorDetection objects with additional pagination information. Use `nodes` if per-object cursors are not needed.
- nodes: list of OktaBehaviorDetections
  - List of OktaBehaviorDetection objects.
- pageInfo: PageInfo
  - General information about this result page.
- count: System.Int32
  - Total number of OktaBehaviorDetection objects matching the request arguments.
