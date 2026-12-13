### OktaHookSubscribedEventConnection
Paginated list of OktaHookSubscribedEvent objects. Each page of the results includes at most 1000 entries. Query the `pageInfo.hasNextPage` field to know whether all objects were returned.

- edges: list of OktaHookSubscribedEventEdges
  - List of OktaHookSubscribedEvent objects with additional pagination information. Use `nodes` if per-object cursors are not needed.
- nodes: list of OktaHookSubscribedEvents
  - List of OktaHookSubscribedEvent objects.
- pageInfo: PageInfo
  - General information about this result page.
- count: System.Int32
  - Total number of OktaHookSubscribedEvent objects matching the request arguments.
