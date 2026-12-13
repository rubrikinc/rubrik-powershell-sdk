### OktaNetworkZoneRegionConnection
Paginated list of OktaNetworkZoneRegion objects. Each page of the results includes at most 1000 entries. Query the `pageInfo.hasNextPage` field to know whether all objects were returned.

- edges: list of OktaNetworkZoneRegionEdges
  - List of OktaNetworkZoneRegion objects with additional pagination information. Use `nodes` if per-object cursors are not needed.
- nodes: list of OktaNetworkZoneRegions
  - List of OktaNetworkZoneRegion objects.
- pageInfo: PageInfo
  - General information about this result page.
- count: System.Int32
  - Total number of OktaNetworkZoneRegion objects matching the request arguments.
