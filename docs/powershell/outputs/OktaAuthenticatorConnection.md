### OktaAuthenticatorConnection
Paginated list of OktaAuthenticator objects. Each page of the results includes at most 1000 entries. Query the `pageInfo.hasNextPage` field to know whether all objects were returned.

- edges: list of OktaAuthenticatorEdges
  - List of OktaAuthenticator objects with additional pagination information. Use `nodes` if per-object cursors are not needed.
- nodes: list of OktaAuthenticators
  - List of OktaAuthenticator objects.
- pageInfo: PageInfo
  - General information about this result page.
- count: System.Int32
  - Total number of OktaAuthenticator objects matching the request arguments.
