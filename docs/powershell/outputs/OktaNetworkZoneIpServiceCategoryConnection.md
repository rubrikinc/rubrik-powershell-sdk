### OktaNetworkZoneIpServiceCategoryConnection
Paginated list of OktaNetworkZoneIpServiceCategory objects. Each page of the results includes at most 1000 entries. Query the `pageInfo.hasNextPage` field to know whether all objects were returned.

- edges: list of OktaNetworkZoneIpServiceCategoryEdges
  - List of OktaNetworkZoneIpServiceCategory objects with additional pagination information. Use `nodes` if per-object cursors are not needed.
- nodes: list of OktaNetworkZoneIpServiceCategorys
  - List of OktaNetworkZoneIpServiceCategory objects.
- pageInfo: PageInfo
  - General information about this result page.
- count: System.Int32
  - Total number of OktaNetworkZoneIpServiceCategory objects matching the request arguments.
