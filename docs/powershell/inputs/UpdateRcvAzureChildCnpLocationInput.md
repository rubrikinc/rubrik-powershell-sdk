### UpdateRcvAzureChildCnpLocationInput
Input for updating a child location of a Rubrik Cloud Vault Azure cloud-native archival group.

- id: System.String
  - The ID of the Rubrik Cloud Vault Azure child location to update.
- redundancy: RcvRedundancy
  - New redundancy for the child location. If not provided, the current redundancy will be used.
- rcvTierOpt: RcsTierEnumType
  - New tier for the child location. If not provided, the current tier will be used.
