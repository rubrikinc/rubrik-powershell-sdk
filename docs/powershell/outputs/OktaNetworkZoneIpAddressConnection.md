### OktaNetworkZoneIpAddressConnection
Paginated list of OktaNetworkZoneIpAddress objects. Each page of the results includes at most 1000 entries. Query the `pageInfo.hasNextPage` field to know whether all objects were returned.

- edges: list of OktaNetworkZoneIpAddressEdges
  - List of OktaNetworkZoneIpAddress objects with additional pagination information. Use `nodes` if per-object cursors are not needed.
- nodes: list of OktaNetworkZoneIpAddresss
  - List of OktaNetworkZoneIpAddress objects.
- pageInfo: PageInfo
  - General information about this result page.
- count: System.Int32
  - Total number of OktaNetworkZoneIpAddress objects matching the request arguments.
