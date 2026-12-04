### GcpSubnetwork
Represents a GCP subnetwork.

- name: System.String
  - Name of the subnetwork.
- region: GcpCloudAccountRegion
  - Region of the subnetwork.
- secondaryRangeNames: list of System.Strings
  - Names of secondary CIDR ranges configured on this subnetwork. Empty when
permissions are insufficient to read the secondary ranges.
