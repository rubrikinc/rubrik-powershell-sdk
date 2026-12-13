### OktaNetworkZoneListMode
Indicates whether a DYNAMIC_V2 zone sub-object list uses include or
exclude mode. Exclude takes priority over include. For IP service
categories, exclude is only populated when include contains
ALL_IP_SERVICES. NOT_CONFIGURED when not applicable.

- NETWORK_ZONE_LIST_MODE_UNSPECIFIED - Default proto3 zero value -- should not be returned explicitly.
- NETWORK_ZONE_LIST_MODE_INCLUDE - Sub-object list represents included items.
- NETWORK_ZONE_LIST_MODE_EXCLUDE - Sub-object list represents excluded items (for IP service categories:
include = ["ALL_IP_SERVICES"] is implied).
- NETWORK_ZONE_LIST_MODE_NOT_CONFIGURED - Zone is not DYNAMIC_V2 (IP or DYNAMIC), so this mode does not apply,
or neither include nor exclude list is populated.
