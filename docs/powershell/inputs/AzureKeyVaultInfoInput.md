### AzureKeyVaultInfoInput
Azure Key Vault details.

- instanceName: System.String
  - Instance name of the Azure Key Vault.
- description: System.String
  - Description of the Azure Key Vault.
- tenantId: System.String
  - Tenant ID for authentication.
- clientId: System.String
  - Client ID for authentication.
- clientSecret: System.String
  - Client secret for authentication.
- vaultUrl: System.String
  - URL of the Azure Key Vault.
- isRscConnectivityRestricted: System.Boolean
  - When true, RSC never connects to the vault; only the execution layer
(CDM, Exocompute, Exotask) does. Defaults to false.
- kmsSubscriptionId: System.String
  - Azure subscription ID (GUID) of the vault. Required when
is_rsc_connectivity_restricted is true, and rejected otherwise: RSC uses it
to reach the vault through Azure Resource Manager.
- resourceGroupName: System.String
  - Resource group of the vault. Required when is_rsc_connectivity_restricted
is true, and rejected otherwise: RSC uses it to reach the vault through
Azure Resource Manager.
