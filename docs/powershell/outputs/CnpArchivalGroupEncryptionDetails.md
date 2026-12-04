### CnpArchivalGroupEncryptionDetails
Encryption details for one CSE-enabled archival group and its
active-key-hierarchy child locations.

- archivalGroupId: System.String
  - Identifier of the archival group.
- name: System.String
  - Display name of the archival group.
- rekeyStatus: ArchivalGroupRekeyStatus
  - Rekey status aggregated across the group's child locations.
- archivalLocations: list of CnpArchivalLocationEncryptionDetailss
  - Child archival locations that have an active key hierarchy, excluding the
template location.
- cloudType: TargetType
  - Cloud type of the archival group.
- regionType: CloudNativeLocTemplateType
  - Whether the archival group's locations use the source workload's region or
a specific configured region.
- encryptionType: TargetEncryptionTypeEnum
  - Encryption type protecting the archival group's data.
- cloudAccount: CloudAccount
  - Cloud account that owns the archival group.
- kmsKey: KeyVaultKeyIdentifierWithKmsName
  - KMS key currently protecting the archival group's master key: the key vault id and name, the key id and
name, the cloud KMS type, and (Azure only) the key version.
