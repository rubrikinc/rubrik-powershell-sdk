### OktaApplicationSchemaConnection
Paginated list of OktaApplicationSchema objects. Each page of the results includes at most 1000 entries. Query the `pageInfo.hasNextPage` field to know whether all objects were returned.

- edges: list of OktaApplicationSchemaEdges
  - List of OktaApplicationSchema objects with additional pagination information. Use `nodes` if per-object cursors are not needed.
- nodes: list of OktaApplicationSchemas
  - List of OktaApplicationSchema objects.
- pageInfo: PageInfo
  - General information about this result page.
- count: System.Int32
  - Total number of OktaApplicationSchema objects matching the request arguments.
