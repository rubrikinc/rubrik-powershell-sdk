### AwsCloudAccountFeaturesWithExoConfigs
AWS cloud accounts with feature and mapped Exocompute account details.

- awsCloudAccount: AwsCloudAccount
  - AWS account details.
- featureDetails: list of FeatureDetails
  - AWS cloud account feature details.
- mappedExocomputeAccount: CloudAccountDetails
  - Mapped Exocompute account details.
- exocomputeConfigs: list of AwsExocomputeGetConfigResponses
  - Exocompute configuration details of the cloud account.
- configs: list of AwsExocomputeGetConfigurationResponses
  - Exocompute configuration details of the cloud account.
- pcrConfig: list of PcrConfigs
  - Private Container Registry configuration for the exocompute account.
- roleChainingAccount: AwsRoleChainingAccount
  - Details of the role chaining account, if enabled.
- exocomputeMappableRegions: list of AwsCloudAccountRegions
  - AWS regions that have protected objects.
- hasCloudDiscovery: System.Boolean
  - Indicates whether cloud discovery is enabled for this AWS account.
- awsRoleCustomization: AwsRoleCustomizationResponseType
  - Role customizations for the AWS account.
