### OktaGroupSchemaConnection
Paginated list of OktaGroupSchema objects. Each page of the results includes at most 1000 entries. Query the `pageInfo.hasNextPage` field to know whether all objects were returned.

- edges: list of OktaGroupSchemaEdges
  - List of OktaGroupSchema objects with additional pagination information. Use `nodes` if per-object cursors are not needed.
- nodes: list of OktaGroupSchemas
  - List of OktaGroupSchema objects.
- pageInfo: PageInfo
  - General information about this result page.
- count: System.Int32
  - Total number of OktaGroupSchema objects matching the request arguments.
