### OktaIdentityProviderConnection
Paginated list of OktaIdentityProvider objects. Each page of the results includes at most 1000 entries. Query the `pageInfo.hasNextPage` field to know whether all objects were returned.

- edges: list of OktaIdentityProviderEdges
  - List of OktaIdentityProvider objects with additional pagination information. Use `nodes` if per-object cursors are not needed.
- nodes: list of OktaIdentityProviders
  - List of OktaIdentityProvider objects.
- pageInfo: PageInfo
  - General information about this result page.
- count: System.Int32
  - Total number of OktaIdentityProvider objects matching the request arguments.
