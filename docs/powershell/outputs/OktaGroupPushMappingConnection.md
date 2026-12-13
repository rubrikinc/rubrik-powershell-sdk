### OktaGroupPushMappingConnection
Paginated list of OktaGroupPushMapping objects. Each page of the results includes at most 1000 entries. Query the `pageInfo.hasNextPage` field to know whether all objects were returned.

- edges: list of OktaGroupPushMappingEdges
  - List of OktaGroupPushMapping objects with additional pagination information. Use `nodes` if per-object cursors are not needed.
- nodes: list of OktaGroupPushMappings
  - List of OktaGroupPushMapping objects.
- pageInfo: PageInfo
  - General information about this result page.
- count: System.Int32
  - Total number of OktaGroupPushMapping objects matching the request arguments.
