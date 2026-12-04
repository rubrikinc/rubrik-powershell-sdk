### UpdateAzureKeyVaultKmsInput
Input to update existing Azure Key Vault details.

- kmsKeyVaultId: System.String
  - UUID of the KMS to update.
- instanceName: System.String
  - Instance name of the Azure Key Vault.
- description: System.String
  - Description of the Azure Key Vault.
- clientId: System.String
  - Client ID for authentication.
- clientSecret: System.String
  - Client secret for authentication.
- kmsSubscriptionId: System.String
  - New Azure subscription ID (GUID) of a restricted vault. Absent: no change.
Rejected for a key manager that RSC connects to.
- resourceGroupName: System.String
  - New resource group of a restricted vault. Absent: no change. Rejected for
a key manager that RSC connects to.
