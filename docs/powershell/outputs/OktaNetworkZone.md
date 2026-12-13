### OktaNetworkZone
Represents an Okta Network Zone backed up from a tenant snapshot.

- id: System.String
  - The network zone's ID.
- name: System.String
  - The network zone's name.
- zoneType: OktaNetworkZoneType
  - The network zone's type.
- status: OktaNetworkZoneStatus
  - The network zone's status.
- usage: OktaNetworkZoneUsage
  - The network zone's usage.
- system: System.Boolean
  - Whether this is a system zone.
- created: DateTime
  - The creation timestamp.
- lastUpdated: DateTime
  - The last updated timestamp.
- proxyType: OktaNetworkZoneProxyType
  - Proxy type filter for DYNAMIC zones. Null for IP and DYNAMIC_V2 zones.
- policyCount: System.Int32
  - Number of policies referencing this zone. Always 0 until relationship impl.
- ipServiceCategoriesMode: OktaNetworkZoneListMode
  - Indicates whether the IP service categories sub-object returns included or
excluded categories. NOT_CONFIGURED for non-DYNAMIC_V2 zones.
- locationsMode: OktaNetworkZoneListMode
  - Indicates whether the regions sub-object returns included or excluded
locations. NOT_CONFIGURED for non-DYNAMIC_V2 zones.
- ipServiceCategoriesTotalCount: System.Int32
  - Total count of IP service categories. 0 for non-DYNAMIC_V2 zones.
- regionsTotalCount: System.Int32
  - Total count of regions/locations. 0 for IP zones.
- ispAsnsTotalCount: System.Int32
  - Total count of ISP ASNs. 0 for IP zones.
- gatewayIpAddressesTotalCount: System.Int32
  - Total count of gateway IP addresses. 0 for non-IP zones.
- trustedProxyIpAddressesTotalCount: System.Int32
  - Total count of trusted proxy IP addresses.
