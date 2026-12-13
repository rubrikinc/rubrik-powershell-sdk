### OktaHookCustomHeaderConnection
Paginated list of OktaHookCustomHeader objects. Each page of the results includes at most 1000 entries. Query the `pageInfo.hasNextPage` field to know whether all objects were returned.

- edges: list of OktaHookCustomHeaderEdges
  - List of OktaHookCustomHeader objects with additional pagination information. Use `nodes` if per-object cursors are not needed.
- nodes: list of OktaHookCustomHeaders
  - List of OktaHookCustomHeader objects.
- pageInfo: PageInfo
  - General information about this result page.
- count: System.Int32
  - Total number of OktaHookCustomHeader objects matching the request arguments.
