# New-RscMutationAws
## Subcommands
### addauthenticationserverbasedcloudaccount
Validates and adds an authentication server-based AWS cloud account. When validation succeeds, the AWS cloud account is added and the features specified in the request are enabled. When validation fails, an error is not returned, but the cause of the failure is specified in the "message" field of the response object.

- There is a single argument of type AddAwsAuthenticationServerBasedCloudAccountInput.
- Returns AddAwsAuthenticationServerBasedCloudAccountReply.
### addiamuserbasedcloudaccount
Adds an IAM user-based AWS cloud account and enables the features specified in the input after successful validation of the request.

- There is a single argument of type AddAwsIamUserBasedCloudAccountInput.
- Returns AddAwsIamUserBasedCloudAccountReply.
### addkms
Add a new AWS KMS connection.

- There is a single argument of type AddAwsKmsInput.
- Returns AddAwsKmsReply.
### addkmswithcloudaccount
Adds an AWS KMS Key Manager whose credentials are resolved from an
onboarded RSC Cloud Account.

- There is a single argument of type AddAwsKmsWithCloudAccountInput.
- Returns AddAwsKmsWithCloudAccountReply.
### bulkdeletecloudaccountwithoutcft
Removes the given features, or all features when none are given, from AWS
cloud accounts added without a CloudFormation template, and reports each
feature's deletion status. Best effort: one failure does not stop the rest.

- There is a single argument of type BulkDeleteAwsCloudAccountWithoutCftInput.
- Returns BulkDeleteAwsCloudAccountWithoutCftReply.
### cloudaccountsmigrateinitiate
Returns the template details needed to move eligible AWS accounts already
in Rubrik under an AWS organization.

- There is a single argument of type AwsCloudAccountsMigrateInitiateInput.
- Returns AwsCloudAccountsMigrateInitiateReply.
### createaccount
Creates a new AWS cloud account.

- There is a single argument of type CreateAwsAccountInput.
- Returns CloudAccount.
### createautomatictargetmapping
Creates an automatic AWS archival group.

- There is a single argument of type CreateAutomaticAwsTargetMappingInput.
- Returns TargetMapping.
### createcloudnativercvstoragesetting
Create Rubrik Cloud Vault storage settings for archiving AWS cloud native protected objects.

- There is a single argument of type CreateCloudNativeRcvAwsStorageSettingInput.
- Returns CreateCloudNativeRcvAwsStorageSettingReply.
### createcloudnativestoragesetting
Create storage settings for archiving AWS cloud native protected objects.

- There is a single argument of type CreateCloudNativeAwsStorageSettingInput.
- Returns CreateCloudNativeAwsStorageSettingReply.
### createcluster
Create a Rubrik Cloud Cluster on AWS.

- There is a single argument of type CreateAwsClusterInput.
- Returns CcProvisionJobReply.
### createexocomputeconfigs
Creates Exocompute configurations for AWS cloud accounts, which set where
Rubrik runs compute for protection tasks.

- There is a single argument of type CreateAwsExocomputeConfigsInput.
- Returns CreateAwsExocomputeConfigsReply.
### creatercvlocationsfromtemplate
Creates Rubrik Cloud Vault AWS locations from the specified location template.

- There is a single argument of type CreateRcvAwsLocationsFromTemplateInput.
- Returns list of Targets.
### creatercvreadertarget
Creates a reader location on a Rubrik cluster for an existing Rubrik Cloud Vault AWS archival location, so the cluster can read and recover data another cluster archived there.

- There is a single argument of type CreateRcvAwsReaderTargetInput.
- Returns Target.
### createreadertarget
Creates a reader location on a Rubrik cluster for an existing AWS archival location, so the cluster can read and recover data another cluster archived there.

- There is a single argument of type CreateAwsReaderTargetInput.
- Returns Target.
### createtarget
Creates an AWS archival target on a Rubrik cluster.

- There is a single argument of type CreateAwsTargetInput.
- Returns Target.
### deletedatacenterkeybasedcloudaccount
Deletes an AWS key-based cloud account for data center archival workloads.

- There is a single argument of type DeleteAwsDataCenterKeyBasedCloudAccountInput.
- Returns System.String.
### deleteexocomputeconfigs
Deletes the given AWS Exocompute configurations.

- There is a single argument of type DeleteAwsExocomputeConfigsInput.
- Returns DeleteAwsExocomputeConfigsReply.
### disconnectexocomputecluster
Disconnects a customer-managed cluster from RSC.

- There is a single argument of type DisconnectAwsExocomputeClusterInput.
- Returns System.String.
### exocomputeclusterconnect
Registers a customer-managed Kubernetes cluster for Exocompute and returns
a kubectl command to run in the cluster, which opens a secure reverse
tunnel to Rubrik.

- There is a single argument of type AwsExocomputeClusterConnectInput.
- Returns AwsExocomputeClusterConnectReply.
### finalizecloudaccountdeletion
Process and finalize deletion of cloud account is the last step in deletion of a feature from cloud account. This endpoint is a MUST for deletion of disconnected features.

- There is a single argument of type FinalizeAwsCloudAccountDeletionInput.
- Returns FinalizeAwsCloudAccountDeletionReply.
### finalizecloudaccountprotection
Process cloud account. This is the second step after validate and create in addition of a feature for cloud account.The CloudFormation stack should be created after this step using the CloudFormation URL provided in the first step.

- There is a single argument of type FinalizeAwsCloudAccountProtectionInput.
- Returns FinalizeAwsCloudAccountProtectionReply.
### patchauthenticationserverbasedcloudaccount
Updates authentication server-based AWS cloud account. Use this mutation to update account details related to role name, certificates, features. The mutation can update one or more certificates associated to an account in a single request. All input fields except account identifier are optional so that any combination of account attributes can be updated in a single call. If none of the optional fields are provided in the input then no updates are performed, and the response does not contain any error message.

- There is a single argument of type PatchAwsAuthenticationServerBasedCloudAccountInput.
- Returns System.Boolean.
### patchiamuserbasedcloudaccount
Updates IAM user-based AWS cloud account. Use this mutation to update account details access/secret keys, role ARN and regions. All input fields except account ID are optional so that any combination of account attributes can be updated in a single call. If none of the optional fields are provided in the input then no updates are performed, and the response does not contain any error message.

- There is a single argument of type PatchAwsIamUserBasedCloudAccountInput.
- Returns System.Boolean.
### preparecloudaccountdeletion
Prepare deletion of cloud account. This is the first step to delete AWS cloud account. It generated template for
deletion of cloud account and does not change any state of account.

- There is a single argument of type PrepareAwsCloudAccountDeletionInput.
- Returns PrepareAwsCloudAccountDeletionReply.
### preparefeatureupdateforcloudaccount
Prepare manual update features to latest version.

- There is a single argument of type PrepareFeatureUpdateForAwsCloudAccountInput.
- Returns PrepareFeatureUpdateForAwsCloudAccountReply.
### registerfeatureartifacts
Registers the AWS account artifacts such as roles in RSC backend while onboarding AWS account in manual flow.

- There is a single argument of type RegisterAwsFeatureArtifactsInput.
- Returns RegisterAwsFeatureArtifactsReply.
### rekeyarchivallocationmasterkeywithkmskey
Starts a job that rekeys the master key of an AWS S3 or Rubrik Cloud Vault
AWS archival location with an AWS KMS key, and returns the job ID. The
location cannot be a reader location or one that is turned off. Track
progress in archivalLocationEncryptionDetails.

- There is a single argument of type RekeyArchivalLocationMasterKeyWithAwsKmsKeyInput.
- Returns RekeyArchivalLocationReply.
### startexocomputedisablejob
Starts a job to disable AWS Exocompute feature. When complete, the job will
disable exocompute feature for the specified AWS Native account.

- There is a single argument of type StartAwsExocomputeDisableJobInput.
- Returns AsyncJobStatus.
### triggercftstatuspolling
Starts a background check that tracks the AWS CloudFormation stack status
for the given cloud account and features. Returns nothing.

- There is a single argument of type AwsTriggerCftStatusPollingInput.
- Returns System.String.
### updateaccount
Updates an existing AWS cloud account.

- There is a single argument of type UpdateAwsAccountInput.
- Returns CloudAccount.
### updateautomatictargetmapping
Updates an automatic AWS archival group. The ID must belong to an AWS archival group, an omitted name keeps the current name, and the Intelligent-Tiering storage class is not supported.

- There is a single argument of type UpdateAutomaticAwsTargetMappingInput.
- Returns TargetMapping.
### updatecloudaccount
Update properties for a given AWS cloud account.

- There is a single argument of type UpdateAwsCloudAccountInput.
- Returns System.String.
### updatecloudaccountfeature
Updates regions, stack ARN, and role ARN for a feature for a given cloud account.

- There is a single argument of type UpdateAwsCloudAccountFeatureInput.
- Returns UpdateAwsCloudAccountFeatureReply.
### updatecloudnativercvstoragesetting
Updates an existing Rubrik Cloud Vault AWS storage setting for archiving
AWS cloud-native protected objects.

- There is a single argument of type UpdateCloudNativeRcvAwsStorageSettingInput.
- Returns UpdateCloudNativeRcvAwsStorageSettingReply.
### updatecloudnativestoragesetting
Update storage settings for archiving AWS cloud native protected objects.

- There is a single argument of type UpdateCloudNativeAwsStorageSettingInput.
- Returns UpdateCloudNativeAwsStorageSettingReply.
### updateexocomputeconfigs
Updates Exocompute configurations for AWS cloud accounts.

- There is a single argument of type UpdateAwsExocomputeConfigsInput.
- Returns UpdateAwsExocomputeConfigsReply.
### updateiampair
Updates the role name for AWS IAM pair.

- There is a single argument of type UpdateAwsIamPairInput.
- Returns System.String.
### updatekms
Updates an existing AWS KMS connection; only the values provided change.

- There is a single argument of type UpdateAwsKmsInput.
- Returns System.String.
### updatetarget
Updates an existing AWS archival target.

- There is a single argument of type UpdateAwsTargetInput.
- Returns Target.
### upgradecloudaccountfeatureswithoutcft
Updates status of AWS cloud account features to connected if they are in update permissions state. This mutation should be used with caution. It should be invoked only after the latest required permissions are granted to the AWS cloud account user used by Rubrik. This mutation does not verify if the required permissions are actually granted to the user or not. Its usage is restricted to only IAM user-based and authentication server-based AWS cloud accounts.

- There is a single argument of type UpgradeAwsCloudAccountFeaturesWithoutCftInput.
- Returns System.Boolean.
### upgradeiamuserbasedcloudaccountpermissions
Set IAM user-based AWS account features status to Connected from Update Permissions state. It should be used by caution from cloud accounts only after latest required permissions are granted to authorized IAM user.

- There is a single argument of type UpgradeAwsIamUserBasedCloudAccountPermissionsInput.
- Returns System.Boolean.
### validateandcreatecloudaccount
Validate and create AWS cloud account. If validation fails, no error is returned and the cause
is present in the "message" field of return object or within admin/child accounts of return
object. In case validation succeeds, it initiates creation of AWS cloud account. This is the
first step to set up native protection.

- There is a single argument of type ValidateAndCreateAwsCloudAccountInput.
- Returns ValidateAndCreateAwsCloudAccountReply.
### validateandcreateorganization
Validate and create an AWS Organization. If validation fails, no error is returned, and the cause is present in
the "message" field of the return object. If validation succeeds, it initiates the creation of an AWS
organization. This is the first step in setting up native protection using AWS Organizations.

- There is a single argument of type ValidateAndCreateAwsOrganizationInput.
- Returns ValidateAndCreateAwsOrganizationReply.
### validateandinitiateoutpostaccount
Validates an AWS Outpost account setup and, if it passes, starts the
CloudFormation stack setup. A validation failure is returned in the reply,
not as an error.

- There is a single argument of type ValidateAndInitiateAwsOutpostAccountInput.
- Returns ValidateAndInitiateAwsOutpostAccountReply.
