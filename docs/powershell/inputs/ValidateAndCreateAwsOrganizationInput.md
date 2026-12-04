### ValidateAndCreateAwsOrganizationInput
Input to validate and set up an AWS organization.

- awsOrgName: System.String
  - AWS Organization native ID.
- cloudType: AwsCloudType
  - Cloud type, Standard or Government, for the Organization.
- accessKey: System.String
  - Access key for an administrator account on AWS with access to AWS Organization. This key is required only when adding cloud accounts using AWS Organizations.
- secretKey: System.String
  - Secret key for an administrator account on AWS with access to AWS Organization. This key is required only when adding cloud accounts using AWS Organizations.
- securityToken: System.String
  - Security token for an administrator account on AWS with access to AWS Organization. This token is required only when adding cloud accounts using AWS Organizations.
