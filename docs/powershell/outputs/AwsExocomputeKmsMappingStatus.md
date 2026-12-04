### AwsExocomputeKmsMappingStatus
Per-account KMS mapping status.

- applicationCloudAccountId: System.String
  - Application cloud account this status is for.
- provisioningStatus: KmsMappingProvisioningStatus
  - Per-account provisioning progress of the KMS mapping.
- kmsSharingMode: KmsSharingMode
  - Live automated-KMS sharing mode of the account's active mapping.
UNSPECIFIED when the account has no active mapping.
- gatewayKmsKeyArn: System.String
  - Primary per-account gateway KMS key ARN. Empty when none.
- stackArn: System.String
  - CloudFormation stack ARN of the account's onboarding stack. Empty for
manually onboarded, IAM-user, and StackSet accounts.
