### KeyVaultKeyIdentifierWithKmsName
Identifies a key in a cloud key vault (Azure Key Vault, AWS KMS or GCP Cloud
KMS), including the key vault's display name.

- keyVaultId: System.String
  - Key vault ID.
- keyVaultName: System.String
  - Key vault display name.
- kmsType: KmsType
  - Key vault type.
- key: KeyVaultKeyDetails
  - The cloud key vault key protecting this location's master key.
