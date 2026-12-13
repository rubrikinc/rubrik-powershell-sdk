### OktaAuthorizationServerConnection
Paginated list of OktaAuthorizationServer objects. Each page of the results includes at most 1000 entries. Query the `pageInfo.hasNextPage` field to know whether all objects were returned.

- edges: list of OktaAuthorizationServerEdges
  - List of OktaAuthorizationServer objects with additional pagination information. Use `nodes` if per-object cursors are not needed.
- nodes: list of OktaAuthorizationServers
  - List of OktaAuthorizationServer objects.
- pageInfo: PageInfo
  - General information about this result page.
- count: System.Int32
  - Total number of OktaAuthorizationServer objects matching the request arguments.
