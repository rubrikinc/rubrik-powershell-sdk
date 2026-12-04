### AwsKmsWithCloudAccountDetails
Details of a Cloud Account-provisioned AWS KMS connection.

- instanceName: System.String
  - Instance name of the AWS KMS.
- description: System.String
  - Description of the AWS KMS.
- cloudAccountId: System.String
  - The onboarded RSC Cloud Account ID that backs this KMS Key Manager.
- region: System.String
  - Region of the KMS, as a display name or an AWS region ID.
- stsRegionEndpoint: System.String
  - Optional custom STS region endpoint.
- kmsRegionEndpoint: System.String
  - Optional custom KMS region endpoint.
