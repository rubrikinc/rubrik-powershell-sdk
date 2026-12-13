# New-RscMutationCloudNative
## Subcommands
### addsqlserverbackupcredentials
Add credentials for the user in the databases with authorization to perform backups.

- There is a single argument of type AddCloudNativeSqlServerBackupCredentialsInput.
- Returns AddCloudNativeSqlServerBackupCredentialsReply.
### checkrbaconnectivity
Check Rubrik Backup Agent (RBA) connectivity for the VMs.

- There is a single argument of type CloudNativeCheckRbaConnectivityInput.
- Returns CloudNativeCheckRbaConnectivityReply.
### clearsqlserverbackupcredentials
Clear credentials for the user with authorization to perform database backups. Credentials are cleared from the object to which they were assigned directly.

- There is a single argument of type ClearCloudNativeSqlServerBackupCredentialsInput.
- Returns ClearCloudNativeSqlServerBackupCredentialsReply.
### createapplication
CreateCloudNativeApplication creates a new cloud native application
definition.

- There is a single argument of type CreateCloudNativeApplicationInput.
- Returns CreateCloudNativeApplicationReply.
### creategcpstoragesetting
Create storage settings for archiving GCP cloud native protected objects.

- There is a single argument of type CreateCloudNativeGcpStorageSettingInput.
- Returns CreateCloudNativeGcpStorageSettingReply.
### createlabelrule
Creates a cloud native label rule, which assigns an SLA Domain to cloud
resources by label.

- There is a single argument of type CreateCloudNativeLabelRuleInput.
- Returns CreateCloudNativeLabelRuleReply.
### creatercvgcpstoragesetting
Create Rubrik Cloud Vault storage settings for archiving GCP cloud native protected objects.

- There is a single argument of type CreateCloudNativeRcvGcpStorageSettingInput.
- Returns CreateCloudNativeRcvGcpStorageSettingReply.
### createtagrule
Creates a cloud native tag rule, which assigns an SLA Domain to cloud
resources by tag.

- There is a single argument of type CreateCloudNativeTagRuleInput.
- Returns CreateCloudNativeTagRuleReply.
### deleteapplication
DeleteCloudNativeApplication deletes a cloud native application by ID.

- There is a single argument of type DeleteCloudNativeApplicationInput.
- Returns System.String.
### deletelabelrule
Deletes a cloud native label rule.

- There is a single argument of type DeleteCloudNativeLabelRuleInput.
- Returns System.String.
### deletetagrule
Deletes a cloud native tag rule.

- There is a single argument of type DeleteCloudNativeTagRuleInput.
- Returns System.String.
### downloadfiles
Download files from a cloud-native snapshot to a cloud download location or a virtual machine.

- There is a single argument of type CloudNativeDownloadFilesInput.
- Returns DownloadFilesReply.
### recoverapplication
RecoverCloudNativeApplication triggers a full workload
recovery for a cloud native application.

- There is a single argument of type RecoverCloudNativeApplicationInput.
- Returns RecoverCloudNativeApplicationReply.
### refreshapplication
RefreshCloudNativeApplication refreshes a cloud native application.

- There is a single argument of type RefreshCloudNativeApplicationInput.
- Returns RefreshCloudNativeApplicationReply.
### setgatewaykmskeys
Sets, per region, the ARN of the AWS KMS key Rubrik uses to re-encrypt
snapshots copied into that region.

- There is a single argument of type SetCloudNativeGatewayKmsKeysInput.
- Returns System.String.
### setupsqlserverbackup
Setup backups on the SQL Server databases using the admin credentials.

- There is a single argument of type SetupCloudNativeSqlServerBackupInput.
- Returns BatchAsyncJobStatus.
### startsnapshotsindexjob
Starts jobs that index the files in the given cloud native snapshots, so
they can be searched. Returns a job ID per snapshot.

- There is a single argument of type StartCloudNativeSnapshotsIndexJobInput.
- Returns BatchAsyncJobStatus.
### updateapplication
UpdateCloudNativeApplication updates an existing cloud native application.

- There is a single argument of type UpdateCloudNativeApplicationInput.
- Returns UpdateCloudNativeApplicationReply.
### updatecustomersettings
Updates the cloud-native customer settings for the calling account and
returns the updated values. Only the fields provided in the input are
persisted; omitted fields are left unchanged.

- There is a single argument of type UpdateCloudNativeCustomerSettingsInput.
- Returns UpdateCloudNativeCustomerSettingsReply.
### updategcpstoragesetting
Updates an existing storage setting for archiving GCP cloud-native
protected objects.

- There is a single argument of type UpdateCloudNativeGcpStorageSettingInput.
- Returns UpdateCloudNativeGcpStorageSettingReply.
### updateindexingstatus
Turns indexing on or off for cloud native workloads: file indexing for virtual machines and disks, and database-object indexing for Amazon RDS instances.

- There is a single argument of type UpdateCloudNativeIndexingStatusInput.
- Returns UpdateCloudNativeIndexingStatusReply.
### updatelabelrule
Updates a cloud native label rule.

- There is a single argument of type UpdateCloudNativeLabelRuleInput.
- Returns System.String.
### updatercvgcpstoragesetting
Renames an existing Rubrik Cloud Vault GCP storage setting used for
archiving GCP cloud-native protected objects.

- There is a single argument of type UpdateCloudNativeRcvGcpStorageSettingInput.
- Returns UpdateCloudNativeRcvGcpStorageSettingReply.
### updaterootthreatmonitoringenablement
Update Threat Monitoring enablement for cloud native roots.

- There is a single argument of type UpdateCloudNativeRootThreatMonitoringEnablementInput.
- Returns System.String.
### updatetagrule
Updates a cloud native tag rule.

- There is a single argument of type UpdateCloudNativeTagRuleInput.
- Returns System.String.
