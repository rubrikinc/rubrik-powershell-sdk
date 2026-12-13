### OktaEventHookConnection
Paginated list of OktaEventHook objects. Each page of the results includes at most 1000 entries. Query the `pageInfo.hasNextPage` field to know whether all objects were returned.

- edges: list of OktaEventHookEdges
  - List of OktaEventHook objects with additional pagination information. Use `nodes` if per-object cursors are not needed.
- nodes: list of OktaEventHooks
  - List of OktaEventHook objects.
- pageInfo: PageInfo
  - General information about this result page.
- count: System.Int32
  - Total number of OktaEventHook objects matching the request arguments.
