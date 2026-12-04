### UpdateAwsKmsInput
Input to update an existing AWS KMS.

- kmsKeyVaultId: System.String
  - ID of the AWS KMS connection.
- instanceName: System.String
  - Optional instance name of the AWS KMS connection.
- description: System.String
  - Optional description of the AWS KMS connection. You can update it to null.
- accessKey: System.String
  - Optional access key for authentication.
- secretKey: System.String
  - Optional secret key for authentication.
- externalId: System.String
  - Optional external ID for authentication.
- stsRegionEndpoint: System.String
  - Optional custom STS region endpoint.
- kmsRegionEndpoint: System.String
  - Optional custom KMS region endpoint.
