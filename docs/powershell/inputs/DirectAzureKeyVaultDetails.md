### DirectAzureKeyVaultDetails
Azure key vault details when app is managed by Customer.

- tenantId: System.String
  - Tenant ID of the Azure Key Vault.
- vaultUrl: System.String
  - URL of the Azure Key Vault.
- clientId: System.String
  - Client ID of the Azure Key Vault.
- clientSecret: System.String
  - Client secret of the Azure Key Vault.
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
