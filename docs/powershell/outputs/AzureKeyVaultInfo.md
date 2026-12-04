### AzureKeyVaultInfo
Azure Key Vault specific information.

- kmsKeyVaultId: System.String
  - KMS UUID of the Azure Key Vault.
- keyVaultUrl: System.String
  - URL of the Azure Key Vault.
- tenantId: System.String
  - Tenant ID of the Azure Key Vault.
- clientId: System.String
  - Client ID of the Azure Key Vault.
- provisioningMethod: ProvisioningMethod
  - Provisioning method of the Azure Key Vault.
- cloudAccountId: System.String
  - Onboarded RSC Cloud Account (Azure subscription) backing this vault.
Empty for DIRECT/SECURE vaults. Mirrors AwsKmsInfo.cloud_account_id.
- region: AzureCloudAccountRegion
  - Azure region of the Key Vault. UNKNOWN_AZURE_REGION when the region is
not known yet, which can be the case for DIRECT/SECURE vaults. Uses the
cloudaccounts region enum so Exocompute APIs, which take the same type,
can consume it without conversion.
- isRscConnectivityRestricted: System.Boolean
  - When true, RSC never connects to the vault; only the execution layer
(CDM, Exocompute, Exotask) does. Defaults to false.
- kmsSubscriptionId: System.String
  - Azure subscription ID of a restricted vault. Empty when RSC connects to
the vault.
- resourceGroupName: System.String
  - Resource group of a restricted vault. Empty when RSC connects to the vault.
- keyVaultType: KmsType
  - The type of Key Vault.
