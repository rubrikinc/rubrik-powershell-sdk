### CnpArchivalLocationEncryptionDetails
Encryption details for one archival location in a CSE-enabled archival group.

- archivalLocationId: System.String
  - Identifier of the archival location.
- region: System.String
  - Region of the archival location.
- encryptionJobsSummary: CnpArchivalLocationEncryptionJobsSummary
  - Status of the location's key-rotation and rekey operations.
- kmsKey: KeyVaultKeyIdentifierWithKmsName
  - KMS key currently protecting the location's master key: the key vault id
and name, the key id/name, the cloud KMS type, and the key version for
Azure Key Vault.
