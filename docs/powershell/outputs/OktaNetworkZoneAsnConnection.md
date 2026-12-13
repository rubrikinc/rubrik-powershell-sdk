### OktaNetworkZoneAsnConnection
Paginated list of OktaNetworkZoneAsn objects. Each page of the results includes at most 1000 entries. Query the `pageInfo.hasNextPage` field to know whether all objects were returned.

- edges: list of OktaNetworkZoneAsnEdges
  - List of OktaNetworkZoneAsn objects with additional pagination information. Use `nodes` if per-object cursors are not needed.
- nodes: list of OktaNetworkZoneAsns
  - List of OktaNetworkZoneAsn objects.
- pageInfo: PageInfo
  - General information about this result page.
- count: System.Int32
  - Total number of OktaNetworkZoneAsn objects matching the request arguments.
