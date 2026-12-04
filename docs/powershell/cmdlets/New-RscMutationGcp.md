# New-RscMutationGcp
## Subcommands
### addcloudaccountmanualauthproject
Adds a new project based on manual auth setup.The auth key is provided
either in this API or set separately via setting global credentials.

- There is a single argument of type AddGcpCloudAccountManualAuthProjectInput.
- Returns AddGcpCloudAccountManualAuthProjectReply.
### bulksetcloudaccountproperties
Sets the properties of GCP cloud accounts.

- There is a single argument of type GcpBulkSetCloudAccountPropertiesInput.
- Returns System.Boolean.
### cloudaccountaddmanualauthproject
Adds a new cloud account for the GCP project which is not already added.

- There is a single argument of type GcpCloudAccountAddManualAuthProjectInput.
- Returns System.Boolean.
### cloudaccountaddprojects
Add cloud account for GCP projects for the given features.

- There is a single argument of type GcpCloudAccountAddProjectsInput.
- Returns GcpCloudAccountAddProjectsReply.
### cloudaccountdeleteprojectsv2
Delete some features for some GCP cloud accounts. The Rubrik objects in the
return value are of the form <GCP project Rubrik ID>:<FEATURE_NAME>.

- There is a single argument of type GcpCloudAccountDeleteProjectsV2Input.
- Returns BatchAsyncJobStatus.
### cloudaccountoauthcomplete
Complete the OAuth flow and pass the authorization code.

- There is a single argument of type GcpCloudAccountOauthCompleteInput.
- Returns GcpCloudAccountOauthCompleteReply.
### cloudaccountoauthinitiate
Initiate a session before doing Gcp OAuth flow.

- There is a single argument of type GcpCloudAccountOauthInitiateInput.
- Returns GcpCloudAccountOauthInitiateReply.
### cloudaccountupgradeprojects
Upgrade cloud account for the given GCP project cloud account IDs and feature.

- There is a single argument of type GcpCloudAccountUpgradeProjectsInput.
- Returns GcpCloudAccountUpgradeProjectsReply.
### creatercvreadertarget
Creates a reader location on a Rubrik cluster for an existing Rubrik Cloud Vault GCP archival location, so the cluster can read and recover data another cluster archived there.

- There is a single argument of type CreateRcvGcpReaderTargetInput.
- Returns Target.
### createreadertarget
Creates a reader location on a Rubrik cluster for an existing GCP archival location, so the cluster can read and recover data another cluster archived there.

- There is a single argument of type CreateGcpReaderTargetInput.
- Returns Target.
### createtarget
Creates a GCP archival location on a Rubrik cluster, managed by Rubrik Security Cloud.

- There is a single argument of type CreateGcpTargetInput.
- Returns Target.
### setdefaultserviceaccountjwtconfig
Sets the default GCP service account authorization key.

- There is a single argument of type GcpSetDefaultServiceAccountJwtConfigInput.
- Returns System.Boolean.
### setexocomputeconfigs
Upsert the exocompute configuration for the given GCP project
based on the provided configs of cloud account ID, VPC and regional
subnets.

- There is a single argument of type SetGcpExocomputeConfigsInput.
- Returns System.String.
### updatetarget
Edits a GCP archival location's mutable fields.

- There is a single argument of type UpdateGcpTargetInput.
- Returns Target.
### upgradecloudaccountpermissionswithoutoauth
Set GCP Cloud Account feature status to Connected from Update Permissions state without any permission validation. It should be used by caution from cloud accounts which have been set up without using OAuth, only after adding the latest permissions that are required.

- There is a single argument of type UpgradeGcpCloudAccountPermissionsWithoutOauthInput.
- Returns UpgradeGcpCloudAccountPermissionsWithoutOauthReply.
