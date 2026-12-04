### AwsKmsInfo
AWS KMS specific information.

- kmsId: System.String
  - KMS UUID of the AWS KMS.
- iamRoleArn: System.String
  - IAM Role ARN of the AWS KMS.
- region: System.String
  - Display name of the AWS KMS region.
- stsRegionEndpoint: System.String
  - Optional STS endpoint for the AWS KMS.
- kmsRegionEndpoint: System.String
  - Optional KMS endpoint for the AWS KMS.
- accessKey: System.String
  - Access key of the AWS KMS.
- externalId: System.String
  - Optional External ID of the AWS KMS.
- provisioningMethod: ProvisioningMethod
  - How the AWS KMS credentials are provisioned. DIRECT_PROVISION for static
credentials (aws_kms); CLOUD_ACCOUNT_PROVISION for cloud-account-backed
rows (aws_kms_cloud_account).
- cloudAccountId: System.String
  - For CLOUD_ACCOUNT_PROVISION, the onboarded RSC Cloud Account ID. Empty for
DIRECT_PROVISION. The UI resolves the display name from
cloudaccounts-service using this ID.
- regionEnum: AwsCommonRegion
  - Region of the AWS KMS. The display name is in `region`.
- keyVaultType: KmsType
  - The type of Key Vault.
