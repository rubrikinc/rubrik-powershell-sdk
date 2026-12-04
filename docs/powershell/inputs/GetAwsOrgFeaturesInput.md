### GetAwsOrgFeaturesInput
Input to get enabled features for an AWS organization.

- orgId: System.String
  - The UUID of the AWS organization.
- isMigrationFlow: System.Boolean
  - Flag to indicate if the request is for migration flow.
- newFeatures: list of CloudAccountFeatures
  - List of new features to add.
- toBeDeletedFeatures: list of CloudAccountFeatures
  - Existing features to delete.
- awsCloudAccounts: list of AwsCloudAccountInputs
  - AWS account native IDs where feature needs to be added or deleted.
