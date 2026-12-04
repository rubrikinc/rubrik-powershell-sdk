### KmsConnectionValidationInput
Details of KMS connection.

- kmsKeyVaultId: System.String
  - ID of the KMS connection when validating an existing connection.
- directAzureKeyVault: DirectAzureKeyVaultDetails
  - Details of new direct Azure Key Vault connection.
- secureAuthAzureKeyVault: SecureAuthAzureKeyVaultDetails
  - Details of new secure authentication enabled Azure Key Vault connection.
- cloudAccountAzureKeyVault: CloudAccountAzureKeyVaultDetails
  - Details of new cloud-based (CLOUD_ACCOUNT_PROVISION) Azure Key Vault
connection, where the Service Principal credentials are resolved from an
onboarded RSC cloud account rather than supplied directly.
- gcpKmsCloudAccount: CloudAccountGcpKmsDetails
  - Details of a new GCP Cloud KMS connection, whose service-account
credentials are resolved from an onboarded RSC cloud account.
