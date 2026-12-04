### OktaUserSchemaConnection
Paginated list of OktaUserSchema objects. Each page of the results includes at most 1000 entries. Query the `pageInfo.hasNextPage` field to know whether all objects were returned.

- edges: list of OktaUserSchemaEdges
  - List of OktaUserSchema objects with additional pagination information. Use `nodes` if per-object cursors are not needed.
- nodes: list of OktaUserSchemas
  - List of OktaUserSchema objects.
- pageInfo: PageInfo
  - General information about this result page.
- count: System.Int32
  - Total number of OktaUserSchema objects matching the request arguments.
