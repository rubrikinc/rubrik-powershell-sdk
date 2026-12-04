### AwsOrgType
AWS organization details.

- orgId: System.String
  - Rubrik owned UUID of the AWS Org.
- orgName: System.String
  - Name of AWS Org.
- orgArn: System.String
  - ARN of the AWS Org.
- rootId: System.String
  - Native id of AWS Org root.
- cloudType: AwsCloudType
  - AWS cloud type for which the Org is added.
- stackSetName: System.String
  - Stack set name with which AWS Org accounts are being managed.
- stackArn: System.String
  - ARN of the stack with which the Org stack set is being managed.
- administratorAccountNativeId: System.String
  - Native id of the AWS Org administrator account.
