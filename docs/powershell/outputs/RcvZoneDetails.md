### RcvZoneDetails
Rubrik Cloud Vault zone, redundancy, and the locations in it.

- zone: RcvRegionBundle
  - Rubrik Cloud Vault zone.
- locations: list of RcvLocationDetails
  - Rubrik Cloud Vault locations in the zone. Empty when the zone has no locations.
- redundancy: RcvRedundancy
  - Rubrik Cloud Vault redundancy.
