### OktaUserConnection
Paginated list of OktaUser objects. Each page of the results includes at most 1000 entries. Query the `pageInfo.hasNextPage` field to know whether all objects were returned.

- edges: list of OktaUserEdges
  - List of OktaUser objects with additional pagination information. Use `nodes` if per-object cursors are not needed.
- nodes: list of OktaUsers
  - List of OktaUser objects.
- pageInfo: PageInfo
  - General information about this result page.
- count: System.Int32
  - Total number of OktaUser objects matching the request arguments.
