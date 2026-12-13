### DevOpsAzureKeyVaultKeyInput
Identifies a specific Azure Key Vault key used as a customer-managed key
for a DevOps organization.

- kmsKeyVaultId: System.String
  - ID of the Azure Key Vault key manager, added with secretless (secure
auth) provisioning. Retrieve it from the naturalId field of the
kmsInstances GraphQL query.
- keyName: System.String
  - Name of the key in the Azure Key Vault.
- keyVersion: System.String
  - Concrete version of the key in the Azure Key Vault. An empty version is
rejected.
