### DevOpsEncryptionKeyInput
Customer-managed encryption key for a DevOps organization. Exactly one key
type must be set. Omit this input to use a Rubrik-managed key.

- azureKeyVaultKey: DevOpsAzureKeyVaultKeyInput
  - Azure Key Vault key. The only supported key type.
