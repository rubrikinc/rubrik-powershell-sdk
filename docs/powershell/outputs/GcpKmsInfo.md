### GcpKmsInfo
GCP Cloud KMS specific information.

- kmsId: System.String
  - KMS UUID of the GCP KMS.
- displayLocationName: System.String
  - Display name of the GCP KMS location (e.g., us-east1, us, global).
Immutable after creation.
- keyRing: System.String
  - Name of the GCP KMS key ring.
- provisioningMethod: ProvisioningMethod
  - How the GCP KMS credentials are provisioned. Always CLOUD_ACCOUNT_PROVISION.
- cloudAccountId: System.String
  - The onboarded RSC Cloud Account (GCP project) backing this KMS.
- location: GcpKmsLocation
  - Cloud KMS location of the key ring. Immutable after creation.
- keyVaultType: KmsType
  - The type of Key Vault.
