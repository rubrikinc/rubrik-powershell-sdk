# New-RscMutationMisc
## Subcommands
### activatedatacategory
Activate data category for a given ID.

- There is a single argument of type ActivateDataCategoryInput.
- Returns ActivateDataCategoryReply.
### activatedatatype
Activate data type for a given ID.

- There is a single argument of type ActivateDataTypeInput.
- Returns ActivateDataTypeReply.
### activatedocumentattribute
Activate document attribute for a given ID.

- There is a single argument of type ActivateDocumentAttributeInput.
- Returns ActivateDocumentAttributeReply.
### addadgroupstohierarchy
AddADGroupsToHierarchyV2 is the V2 GraphQL entry point for
AddADGroupsToHierarchy.

- There is a single argument of type AddAdGroupsToHierarchyInput.
- Returns RequestStatus.
### addclouddirectgenerics3tenantcredentials
AddCloudDirectGenericS3TenantCredential adds or updates a tenant credential
on an existing generic S3 system (upsert by name).

- There is a single argument of type AddCloudDirectGenericS3TenantCredentialsInput.
- Returns System.String.
### addclouddirectkerberoscredential
AddCloudDirectKerberosCredential creates a new Kerberos credential for NCD systems.

- There is a single argument of type AddCloudDirectKerberosCredentialInput.
- Returns AddCloudDirectKerberosCredentialReply.
### addclouddirectsharestosystem
Add shares (NFS, NFS4, or SMB) to an existing system.

- There is a single argument of type AddCloudDirectSharesToSystemInput.
- Returns AddCloudDirectSharesToSystemReply.
### addclouddirectsystem
AddCloudDirectSystem is used to add a new system to the NCD cluster.

- There is a single argument of type AddCloudDirectSystemInput.
- Returns AddCloudDirectSystemReply.
### addconfiguredgrouptohierarchy
Adds a configured group to the O365 hierarchy.

- There is a single argument of type AddConfiguredGroupToHierarchyInput.
- Returns AddConfiguredGroupToHierarchyReply.
### addcustomintelfeed
Add custom intel feed.

- There is a single argument of type AddCustomIntelFeedInput.
- Returns AddCustomIntelFeedReply.
### addemaildomainallowlistentries
Adds email domains or email addresses to the sign-up allowlist. The whole batch fails if any value is
invalid or already listed.

- There is a single argument of type AddEmailDomainAllowlistEntriesInput.
- Returns System.String.
### addidentityprovider
Add a new identity provider.

- There is a single argument of type AddIdentityProviderInput.
- Returns AddIdentityProviderReply.
### addinventoryworkloads
Add account level inventory workloads.

- There is a single argument of type AddInventoryWorkloadsInput.
- Returns System.Boolean.
### addipwhitelistentries
Add entries to the IP allowlist.

- There is a single argument of type AddIpWhitelistEntriesInput.
- Returns System.String.
### addmysqlinstance
Create a MySQL database instance

Supported in v9.3+
Start an asynchronous job to create an instance of MySQL database.

- There is a single argument of type AddMysqldbInstanceInput.
- Returns AddMysqldbInstanceResponse.
### addroleassignments
Add RBAC role assignments to the given users and/or groups.
Existing role assignments are preserved.

- There are 3 arguments.
    - userIds - list of System.Strings: List of user IDs.
    - groupIds - list of System.Strings: List of group IDs.
    - roleIds - list of System.Strings: List of role IDs to assign.
- Returns System.Boolean.
### addsupportcasecomment
AddSupportCaseComment posts a new comment to a support case.

- There is a single argument of type AddSupportCaseCommentInput.
- Returns AddSupportCaseCommentReply.
### addvlan
Add VLAN to Rubrik cluster.

- There is a single argument of type AddVlanInput.
- Returns ResponseSuccess.
### addvmappconsistentspecs
Saves the application-consistency settings for Azure virtual machines,
used to take application-consistent snapshots.

- There is a single argument of type AddVmAppConsistentSpecsInput.
- Returns AddVmAppConsistentSpecsReply.
### airgapstatus
Sets whether a Rubrik cluster is marked as air-gapped. Despite its noun name, this is a mutation that updates the status.

- There is a single argument of type AirGapStatusInput.
- Returns System.String.
### airupdatemcpgateway
Update an MCP gateway in place: rename it and/or change its member MCP
servers. The gateway id and endpoint stay stable across the update.

- There is a single argument of type AirUpdateMcpGatewayInput.
- Returns AirUpdateMcpGatewayReply.
### approvetprrequest
Approve a two-person rule (TPR) request with optional comments.

- There is a single argument of type ApproveTprRequestInput.
- Returns System.String.
### archivecrawl
Archive a crawl.

- There is a single argument of type System.String.
- Returns System.String.
### assignclouddirectcopyschedule
AssignCloudDirectCopySchedule links a batch of source shares to an
existing copy schedule. The result reports the outcome for each share.

- There is a single argument of type AssignCloudDirectCopyScheduleInput.
- Returns AssignCloudDirectCopyScheduleReply.
### assignobjectstotag
Assign objects to a tag.

- There is a single argument of type AssignObjectsToTagInput.
- Returns System.String.
### assignobjectstotags
Assign objects to multiple tags.

- There is a single argument of type AssignObjectsToTagsInput.
- Returns System.String.
### assignvmname
AssignVmName assigns a user-defined display name to an NCD virtual machine
device. Names must be unique within a cluster. Duplicate names within the
same cluster are rejected. Assigning a new name to a device that already
has one replaces the previous name.

- There is a single argument of type AssignVmNameInput.
- Returns System.String.
### backupdevopsrepository
Take a backup of a DevOps repository.

- There is a single argument of type BackupDevOpsRepositoryInput.
- Returns BackupDevOpsRepositoryReply.
### batchdeassignrolefromusergroups
Batch deassign roles from the given user groups.

- There is a single argument of type list of UserGroupToRolesInputs.
- Returns System.Boolean.
### batchquarantineoperations
Quarantines or releases from quarantine at workload and file version.

- There is a single argument of type BatchQuarantineOperationsInput.
- Returns System.String.
### batchrefreshdomains
Starts on-demand refresh jobs for the given Active Directory domains; track it with
activeDirectoryAsyncRequestStatus for each returned request.

- There is a single argument of type list of System.Strings.
- Returns BatchAsyncRequestStatus.
### batchtriggerexocomputehealthcheck
Initiates an on-demand Exocompute health check for a batch of exocompute configurations across regions.

- There is a single argument of type BatchTriggerExocomputeHealthCheckInput.
- Returns BatchTriggerExocomputeHealthCheckReply.
### bulkaddkmipserver
Adds a KMIP (Key Management Interoperability Protocol) server to the given Rubrik clusters.
Returns succeeded=true once the change is accepted, not when it is applied on every
cluster.

- There is a single argument of type BulkAddKmipServerInput.
- Returns BulkAddKmipServerReply.
### bulkcreatefusioncomputevmbackup
Initiate on-demand backups for multiple FusionCompute virtual machines in
a single request. Fans out to the per-virtual-machine CDM REST endpoint
server-side and returns one AsyncRequestStatus per input ID, in the same
order. A per-virtual-machine failure (translation, RBAC inside CDM,
cluster-unreachable, or per-virtual-machine timeout) appears as an entry
with `error` populated; the request itself does not return an RPC error
for per-virtual-machine failures.

- There is a single argument of type BulkCreateFusionComputeVmBackupInput.
- Returns BatchAsyncRequestStatus.
### bulkcreatenasfilesets
Creates filesets for a list of NAS shares from one fileset template.

- There is a single argument of type BulkCreateNasFilesetsInput.
- Returns BulkCreateNasFilesetsReply.
### bulkobjectpause
Toggle pause at object level and refresh pause status of their descendants.

- There is a single argument of type ToggleObjectPauseReq.
- Returns ToggleObjectPauseRes.
### bulkupdatenasnamespaces
Update NAS namespaces with SMB credentials

Supported in v8.1+
Add, update, or remove SMB credentials for NAS namespaces.

- There is a single argument of type BulkUpdateNasNamespacesInput.
- Returns System.String.
### bulkupdatesupporttunnel
Updates the support tunnel status for multiple Rubrik clusters in bulk.

- There is a single argument of type BulkUpdateSupportTunnelInput.
- Returns BulkUpdateSupportTunnelReply.
### bulkupdatesystemconfig
Turns on or off a forced full backup after a primary (master) host failover for several SAP HANA systems, on Rubrik cluster version 9.5 or later. Runs synchronously: the returned status and result are final and there is no job to track with jobInfo.

- There is a single argument of type BulkUpdateSapHanaSystemConfigInput.
- Returns AsyncRequestStatus.
### canceldownloadpackage
Cancels download package job of a cluster.

- There is a single argument of type System.String.
- Returns CancelJobReply.
### cancelscheduledupgrade
Cancels scheduled upgrade job of a cluster.

- There is a single argument of type System.String.
- Returns CancelJobReply.
### canceltaskchain
Cancels the taskchain.

- There is a single argument of type System.String.
- Returns RequestStatus.
### canceltprrequest
Cancel a two-person rule (TPR) request with optional comments.

- There is a single argument of type CancelTprRequestInput.
- Returns System.String.
### changecurrentuserpassword
Change the password for the current user.

- There is a single argument of type ChangeCurrentUserPasswordInput.
- Returns System.String.
### changepassword
Changes a user's password without sending an email.

- There is a single argument of type ChangePasswordInput.
- Returns System.Boolean.
### cleanuprecoveries
Schedules a cleanup job for each given recovery and reports, per
recovery, whether it was scheduled. Follow each cleanup with recoveries
until its status is CLEANUP_SUCCEEDED or CLEANUP_FAILED.

- There is a single argument of type CleanupRecoveriesInput.
- Returns CleanupRecoveriesReply.
### closesupportcase
CloseSupportCase closes a support case with an optional comment.

- There is a single argument of type CloseSupportCaseInput.
- Returns CloseSupportCaseReply.
### clouddirectaddsubdirbackup
CloudDirectAddSubdirBackup is used to add Details of Subdir for backup.

- There is a single argument of type CloudDirectAddSubdirBackupInput.
- Returns CloudDirectAddSubdirBackupReply.
### clouddirectsetkerberosenforceconfig
CloudDirectSetKerberosEnforceConfig sets the Kerberos enforcement configuration for a specific protocol.

- There is a single argument of type CloudDirectSetKerberosEnforceConfigInput.
- Returns CloudDirectSetKerberosEnforceConfigReply.
### clouddirectsetwanthrottlesettings
CloudDirectSetWanThrottleSettings is used to set WAN Throttle Settings for the NCD cluster.

- There is a single argument of type CloudDirectSetWanThrottleSettingsInput.
- Returns CloudDirectSetWanThrottleSettingsReply.
### clouddirectsystemdelete
CloudDirectSystemDelete is used to delete the system.

- There is a single argument of type CloudDirectSystemDeleteInput.
- Returns System.String.
### clouddirectsystemrescan
CloudDirectSystemRescan is used to rescan a system already
added to the NCD cluster.

- There is a single argument of type CloudDirectSystemRescanInput.
- Returns CloudDirectSystemRescanReply.
### clouddirectvalidatesubdir
CloudDirectValidateSubdir is used to validate SubDir on an export.

- There is a single argument of type CloudDirectValidateSubdirInput.
- Returns CloudDirectValidateSubdirReply.
### completegithubappinstallation
Completes the GitHub App installation (step 3 of the 3-step flow).

After calling completeGitHubAppRegistration (step 2) and the user
installs the app on their GitHub organization, GitHub provides an
installation ID. Pass this ID along with the session ID from step 1 to
finalize the setup. After this step the GitHub App is fully configured
and ready for use.

- There is a single argument of type CompleteGitHubAppInstallationInput.
- Returns System.String.
### completegithubappregistration
Completes the GitHub App registration (step 2 of the 3-step flow).

After calling startGitHubAppSetup (step 1) and the user creates the app
on GitHub using the manifest, GitHub returns a setup code. Pass this code
along with the session ID from step 1 to exchange it for app credentials.
Returns the installation URL where the user should install the app on
their GitHub organization.

- There is a single argument of type CompleteGitHubAppRegistrationInput.
- Returns CompleteGitHubAppRegistrationReply.
### completeuploadsession
Complete the upload session with Minio.

- There is a single argument of type CompleteUploadSessionInput.
- Returns CompleteUploadSessionReply.
### configurelogexport
Enables log export (log streaming) on an SLA Managed Volume and returns the status of the asynchronous request. Disabling is not supported: passing false, or enabling it when it is already on, returns an error. Requires Rubrik CDM 9.0 or later.

- There is a single argument of type ConfigureLogExportInput.
- Returns AsyncRequestStatus.
### confirmpartupload
Confirm the upload of a part of the CDM package.

- There is a single argument of type ConfirmPartUploadInput.
- Returns ConfirmPartUploadReply.
### createautomatedrestoremysqldbinstance
Initiates a job to restore the MySQL instance on the given target MySQL instance. Supported in v9.5.

- There is a single argument of type CreateAutomatedRestoreMysqldbInstanceInput.
- Returns CreateAutomatedRestoreMysqldbInstanceReply.
### createclouddirectcopyschedule
CreateCloudDirectCopySchedule creates a copy schedule on the NCD cluster.
The destination (a NAS share or a cloud target) must be set at creation.

- There is a single argument of type CreateCloudDirectCopyScheduleInput.
- Returns CreateCloudDirectCopyScheduleReply.
### createcustomanalyzer
Create a new custom analyzer.

- There is a single argument of type CreateCustomAnalyzerInput.
- Returns Analyzer.
### createcustomdatatype
Create a new custom data type.

- There is a single argument of type CreateCustomDataTypeInput.
- Returns CreateCustomDataTypeReply.
### createdistributionlistdigestbatch
Creates distribution list digests that email activity summaries to each digest's eventDigestConfig.emailAddresses. A digest with no email address or an invalid activity type rejects the whole request.

- There is a single argument of type CreateDistributionListDigestBatchInput.
- Returns System.String.
### createeventdigestbatch
Creates one event digest, a periodic email summary of events, per entry in the batch.

- There is a single argument of type CreateEventDigestBatchInput.
- Returns System.String.
### createfusioncomputemount
Mount a FusionCompute virtual machine from a snapshot.

- There is a single argument of type CreateFusionComputeMountInput.
- Returns AsyncRequestStatus.
### createfusioncomputevmbackup
Initiate an on-demand backup for a FusionCompute virtual machine.

- There is a single argument of type CreateFusionComputeVmBackupInput.
- Returns AsyncRequestStatus.
### createguestcredential
Create guest OS credentials.

- There is a single argument of type CreateGuestCredentialInput.
- Returns CreateGuestCredentialReply.
### createlegalhold
Place legal hold on snapshots.

- There is a single argument of type CreateLegalHoldInput.
- Returns CreateLegalHoldReply.
### createondemandglueicebergtablebackup
Schedules an on-demand job to take a backup snapshot of a Glue
Iceberg table.

- There is a single argument of type CreateOnDemandGlueIcebergTableBackupInput.
- Returns CreateOnDemandGlueIcebergTableBackupReply.
### createondemands3tablesicebergtablebackup
Schedules an on-demand job to take a backup snapshot of an S3 Tables
Iceberg table.

- There is a single argument of type CreateOnDemandS3TablesIcebergTableBackupInput.
- Returns CreateOnDemandS3TablesIcebergTableBackupReply.
### createondemandvolumegroupbackup
Create on-demand snapshot for the Volume Group

Supported in v5.3+
Create an on-demand snapshot for the given Volume Group ID.

- There is a single argument of type CreateOnDemandVolumeGroupBackupInput.
- Returns AsyncRequestStatus.
### createpasskey
Registers a passkey for the calling user's sign-in. Use editPasskey to rename it and deletePasskey to
remove it.

- There is a single argument of type CreatePasskeyInput.
- Returns CreatePasskeyReply.
### createrecoveryplanv2
Creates a recovery plan from the given configuration and returns the plan
ID and the IDs of its recovery specifications.

- There is a single argument of type CreateRecoveryPlanV2Input.
- Returns CreateRecoveryPlanV2Reply.
### createrecoveryschedulev2
Creates a recovery schedule for a recovery plan.

- There is a single argument of type CreateRecoveryScheduleV2Input.
- Returns System.String.
### createrecoveryspecs
Creates recovery specifications for a recovery plan.

- There is a single argument of type CreateRecoverySpecsInput.
- Returns CreateRecoverySpecsReply.
### creatersctag
Creates an RSC tag.

- There is a single argument of type CreateRscTagInput.
- Returns CreateRscTagReply.
### creates3bucket
Creates an S3 bucket in the given AWS region, with its access control,
tags, and versioning settings.

- There is a single argument of type CreateS3BucketInput.
- Returns CreateS3BucketReply.
### createssousers
Create SSO users.

- There is a single argument of type CreateSsoUsersInput.
- Returns CreateSsoUsersReply.
### createsupportcase
Create a support case.

- There is a single argument of type CreateSupportCaseInput.
- Returns CreateSupportCaseReply.
### createvappsinstantrecovery
Initiate instant recovery from vApp snapshots.

- There is a single argument of type CreateVappsInstantRecoveryInput.
- Returns CreateVappsInstantRecoveryReply.
### createviolationremediation
Create remediation for targets.

- There is a single argument of type CreateViolationRemediationInput.
- Returns CreateRemediationMetadata.
### createvrm
Add a FusionCompute VRM instance

Supported in v9.6+
Create a FusionCompute VRM instance by providing the hostname and account credentials of the FusionCompute VRM. Establishes a connection to the VRM instance and retrieves all associated metadata objects.

- There is a single argument of type CreateVrmInput.
- Returns CreateVrmReply.
### deactivatecustomanalyzer
Deactivate a custom analyzer.

- There are 2 arguments.
    - analyzerId - System.String: Identifier of the custom analyzer to deactivate.
    - disableAnalyzer - System.Boolean: If true, disable the underlying requested analyzer.
- Returns System.String.
### deactivatedatatype
Deactivate data type for a given ID.

- There is a single argument of type DeactivateDataTypeInput.
- Returns DeactivateDataTypeReply.
### deactivatedocumentattribute
Deactivate document attribute for a given ID.

- There is a single argument of type DeactivateDocumentAttributeInput.
- Returns DeactivateDocumentAttributeReply.
### deactivateotherspat
Deactivates personal access tokens that belong to other users in the caller's organization and ends their
sessions. Fails if any ID does not exist or belongs to another organization.

- There is a single argument of type DeactivateOthersPatInput.
- Returns System.String.
### deactivateownpat
Deactivates the caller's own personal access token and ends every session issued with it; an already inactive
token is left as is. Use deactivateOthersPat for other users' tokens.

- There is a single argument of type DeactivateOwnPatInput.
- Returns System.String.
### deleteadgroupsfromhierarchy
DeleteADGroupsFromHierarchyV2 is the V2 GraphQL entry point for
DeleteADGroupsFromHierarchy.

- There is a single argument of type DeleteAdGroupsFromHierarchyInput.
- Returns RequestStatus.
### deletebrandlogo
Removes the brand logo for the account.

- The deletebrandlogo subcommand takes no arguments.
- Returns System.String.
### deletecephsetting
Delete a Ceph setting for an OpenStack Availability Zone

Supported in v9.5+
Delete a specific Ceph storage setting for an OpenStack Availability Zone.

- There is a single argument of type DeleteCephSettingInput.
- Returns System.String.
### deleteclouddirectcopyschedule
DeleteCloudDirectCopySchedule deletes a Cloud Direct copy schedule on the
NCD cluster. The schedule and its share assignment records are removed.

- There is a single argument of type DeleteCloudDirectCopyScheduleInput.
- Returns DeleteCloudDirectCopyScheduleReply.
### deleteclouddirectgenerics3tenantcredential
DeleteCloudDirectGenericS3TenantCredential removes a tenant credential from a generic S3 system.

- There is a single argument of type DeleteCloudDirectGenericS3TenantCredentialInput.
- Returns System.String.
### deleteclouddirectkerberoscredential
DeleteCloudDirectKerberosCredential deletes an existing Kerberos credential for NCD systems.

- There is a single argument of type DeleteCloudDirectKerberosCredentialInput.
- Returns System.String.
### deletedistributionlistdigestbatch
Delete specific distribution list digests.

- There is a single argument of type DeleteDistributionListDigestBatchInput.
- Returns System.String.
### deleteeventdigest
Deletes every event digest for the given recipient users.

- There is a single argument of type DeleteEventDigestInput.
- Returns System.String.
### deletefusioncomputemount
Delete a mounted FusionCompute virtual machine.

- There is a single argument of type DeleteFusionComputeMountInput.
- Returns AsyncRequestStatus.
### deletefusioncomputevrm
Delete a FusionCompute VRM instance

Supported in v9.6+
Delete a FusionCompute VRM instance object and archive all associated objects.

- There is a single argument of type DeleteFusionComputeVrmInput.
- Returns AsyncRequestStatus.
### deleteguestcredentialbyid
Delete guest OS credentials.

- There is a single argument of type DeleteGuestCredentialByIdInput.
- Returns System.Boolean.
### deleteidentityproviderbyid
Delete an identity provider.

- There is a single argument of type DeleteIdentityProviderByIdInput.
- Returns System.String.
### deleteintelfeed
Delete intel feed.

- There is a single argument of type DeleteIntelFeedInput.
- Returns System.String.
### deleteipwhitelistentries
Delete entries from the IP allowlist.

- There is a single argument of type DeleteIpWhitelistEntriesInput.
- Returns System.String.
### deletekmipserver
Removes a KMIP (Key Management Interoperability Protocol) server from the given Rubrik
clusters. Returns succeeded=true once the removal is accepted, not when it is applied on
every cluster.

- There is a single argument of type DeleteKmipServerInput.
- Returns DeleteKmipServerReply.
### deletekmsinstance
Deletes a key manager (KMS instance) of any type by its ID.

- There is a single argument of type DeleteKmsInstanceInput.
- Returns System.String.
### deletemvcprofiles
DeleteMvcProfiles archives the minimum viable company profiles.

- There is a single argument of type DeleteMvcProfilesInput.
- Returns System.String.
### deletemysqldbinstancelivemount
Delete a Live Mount of a MySQL instance

Supported in v9.4+
Deletes the Live Mount of a MySQL instance associated with the specified ID.

- There is a single argument of type DeleteMysqldbInstanceLiveMountInput.
- Returns AsyncRequestStatus.
### deletemysqlinstance
Delete a MySQL instance

Supported in v9.3+
Initiates a job to delete a MySQL instance. GET /mysqldb/instance/request/{id} endpoint can be used to monitor the progress of the job.

- There is a single argument of type DeleteMysqldbInstanceInput.
- Returns AsyncRequestStatus.
### deletepasskey
Delete a passkey for the user.

- There is a single argument of type DeletePasskeyInput.
- Returns DeletePasskeyReply.
### deleterecoveryplansv2
Deletes recovery plans.

- There is a single argument of type DeleteRecoveryPlansV2Input.
- Returns DeleteRecoveryPlansV2Reply.
### deleterecoveryschedulev2
Deletes a recovery schedule for a recovery plan.

- There is a single argument of type DeleteRecoveryScheduleV2Input.
- Returns System.String.
### deletersctag
Deletes an RSC tag.

- There is a single argument of type DeleteRscTagInput.
- Returns System.String.
### deleteuserdevice
Deletes a user login device.

- There is a single argument of type DeleteUserDeviceInput.
- Returns System.String.
### deletevolumegroupmount
Request to delete a mount

Supported in v5.0+
Create a request to delete a mount. If there are volumes mounted on a target host, this will use best-effort to unmount those volumes from the host, and proceed to unmount storage on Rubrik.

- There is a single argument of type DeleteVolumeGroupMountInput.
- Returns AsyncRequestStatus.
### denytprrequests
Deny two-person rule (TPR) requests with optional comments.

- There is a single argument of type DenyTprRequestsInput.
- Returns System.String.
### deregisterprivatecontainerregistry
Deregister the Private Container Registry (PCR) for an Exocompute account.

- There is a single argument of type DeregisterPrivateContainerRegistryInput.
- Returns System.String.
### disableemaildomainallowlist
Stops enforcing the email domain allowlist. Existing entries are kept and apply again after
enableEmailDomainAllowlist.

- The disableemaildomainallowlist subcommand takes no arguments.
- Returns System.String.
### disablesupportuseraccess
Disables a Rubrik Support representative's access to the customer's account.

- There is a single argument of type DisableSupportUserAccessInput.
- Returns System.String.
### disabletprorg
Turns off quorum authorization (two-person rule) for an organization.

- There is a single argument of type DisableTprOrgInput.
- Returns System.String.
### dissolvelegalhold
Dissolve legal hold on snapshots.

- There is a single argument of type DissolveLegalHoldInput.
- Returns DissolveLegalHoldReply.
### editpasskey
Renames one of the calling user's passkeys.

- There is a single argument of type EditPasskeyInput.
- Returns EditPasskeyReply.
### edituserdevice
Edits a user login device's name.

- There is a single argument of type EditUserDeviceInput.
- Returns System.String.
### enableautomaticfmdupload
Enable/disable auto fmd upload on given cluster.

- There is a single argument of type EnableAutomaticFmdUploadInput.
- Returns EnableAutomaticFmdUploadReply.
### enabledisableappconsistency
Turns application-consistent snapshots on or off for an Azure virtual
machine.

- There is a single argument of type EnableDisableAppConsistencyInput.
- Returns EnableDisableAppConsistencyReply.
### enableemaildomainallowlist
Turns on the email domain allowlist, so only listed email domains and addresses are permitted; check an
address with isEmailAllowedByDomainAllowlist.

- The enableemaildomainallowlist subcommand takes no arguments.
- Returns System.String.
### enablesupportuseraccess
Enables a Rubrik Support representative's access to the customer's account.

- There is a single argument of type EnableSupportUserAccessInput.
- Returns System.String.
### enabletprorg
Turns on quorum authorization (two-person rule) for an organization.

- There is a single argument of type EnableTprOrgInput.
- Returns System.String.
### enternodemaintenancemode
Places a single node of a Rubrik cluster into maintenance mode.

- There is a single argument of type EnterNodeMaintenanceModeInput.
- Returns EnterNodeMaintenanceModeReply.
### escalatesupportcasewithcomment
EscalateSupportCaseWithComment escalates a support case and posts a required comment.

- There is a single argument of type EscalateSupportCaseWithCommentInput.
- Returns EscalateSupportCaseWithCommentReply.
### excludevmdisks
Exclude or include virtual disks during snapshot.

- There is a single argument of type list of ExcludeVmDisksInputs.
- Returns RequestSuccess.
### executetprrequests
Execute two-person rule (TPR) requests.

- There is a single argument of type ExecuteTprRequestsInput.
- Returns System.String.
### exitnodemaintenancemode
Returns a single node of a Rubrik cluster to service after verifying the
node is healthy.

- There is a single argument of type ExitNodeMaintenanceModeInput.
- Returns ExitNodeMaintenanceModeReply.
### expiresnoozeddirectories
Expire snoozed directories.

- There is a single argument of type ExpireSnoozedDirectoriesInput.
- Returns ExpireSnoozedDirectoriesReply.
### exportpermissions
Generates a CSV file containing permissions information
for the specified paths in a snapshot.

- There is a single argument of type ExportPermissionsInput.
- Returns ExportPermissionsReply.
### exportprincipalssummary
Export the user summary data.

- There are 3 arguments.
    - filter - ExportPrincipalsSummaryFilterInput: Filter to be applied when exporting principal summaries.
    - timelineDate - System.String: Date for which the results will be retrieved.
    - historicalDeltaDays - System.Int32: Number of historical days to go backward in time to calculate the delta.
- Returns ExportPrincipalSummaryResp.
### generatecdmtotpsecret
Generate a TOTP secret key for the given user

Supported in v5.3+
Use this endpoint to generate the time-based one time password (TOTP) secret key for a specified user account. The secret is a key value encoded in Base32 and includes a URI for generating a scannable QR code.

- There is a single argument of type GenerateCdmTotpSecretInput.
- Returns GenerateCdmTotpSecretReply.
### generateconfigprotectionrestoreform
Generate restore form for the configuration backup file.

- There is a single argument of type GenerateConfigProtectionRestoreFormInput.
- Returns GenerateConfigProtectionRestoreFormReply.
### generateedgeregistrationcodes
Generates OAuth registration codes for registering the given number of Rubrik Edge
instances with Rubrik Security Cloud, along with the OVA and Windows tool download links.
Each call creates and stores a new single-use registration code for every requested
Rubrik Edge, so the call is not idempotent and retrying it issues additional codes.

- There is a single argument of type GenerateEdgeRegistrationCodesInput.
- Returns GenerateEdgeRegistrationCodesReply.
### generatepresignedurlfordownload
Generate a presigned URL for downloading a specific package in CDM.

- There is a single argument of type GeneratePresignedUrlForDownloadInput.
- Returns GeneratePresignedUrlForDownloadReply.
### generatepresignedurlforpartupload
Generate a presigned URL for uploading a part of the CDM package.

- There is a single argument of type GeneratePresignedUrlForPartUploadInput.
- Returns GeneratePresignedUrlForPartUploadReply.
### generatesupportbundle
Collect log files from the cluster

Supported in v5.0+
To be used by Admin to collect necessary Rubrik's log files from all the nodes. Both event_id and reqeust_ids are optional. If nothing is specified, the whole support bundle is to be collected, if event_id is specified, the reqeuest_ids is ignored. If request id is specified, only collect logs related to the specific request, otherwise collect all the logs.

- There is a single argument of type GenerateSupportBundleInput.
- Returns AsyncRequestStatus.
### getdownloadurl
Get the download URL for a user file.

- There is a single argument of type System.Int64.
- Returns UserDownloadUrl.
### hiderevealnasnamespaces
Hide and reveal NAS namespaces

Supported in v7.0+
Hide individually selected NAS namespaces by setting the "action" field to "Hide". Reveal the selected NAS namespaces by setting the "action" field to "Reveal".

- There is a single argument of type HideRevealNasNamespacesInput.
- Returns System.String.
### initializeuploadsession
Initialize a new upload session for CDM package upload.

- There is a single argument of type InitializeUploadSessionInput.
- Returns InitializeUploadSessionReply.
### installiofilter
Install the Rubrik ioFilter to the VMware cluster with a specific ID

Supported in v5.1+
Install the latest version of Rubrik ioFilter to the VMware cluster with a specific ID. The cluster must be in maintenance mode to install the ioFilter successfully. The vCenter of the VMware compute cluster must be of version 6.7 and above.

- There is a single argument of type InstallIoFilterInput.
- Returns RequestSuccess.
### invitessogroup
Assigns roles to SSO groups in the current organization using the given group name and role IDs.

- There is a single argument of type InviteSsoGroupInput.
- Returns System.Boolean.
### linuxrbsbulkinstall
Bulk install and register RBS on Linux host.

- There is a single argument of type LinuxRbsBulkInstallInput.
- Returns LinuxRbsBulkInstallReply.
### lockcyberrecovery
Locks a cyber recovery to prevent modifications or deletions.

- There is a single argument of type LockCyberRecoveryInput.
- Returns System.String.
### lockusersbyadmin
Specifies the endpoint through which the admin can lock the user accounts.

- There is a single argument of type LockUsersByAdminInput.
- Returns System.String.
### logoutfromrubriksupportportal
Logout from Rubrik support portal using username.

- The logoutfromrubriksupportportal subcommand takes no arguments.
- Returns SupportPortalLogoutReply.
### makeprimary
Makes this Rubrik cluster the primary cluster for the backup agent on the given hosts, or on every host whose primary is a given cluster.

- There is a single argument of type MakePrimaryInput.
- Returns AsyncRequestStatus.
### manageprotectionforlinkedobjects
Manage protection for linked objects, allowing objects to be linked or unlinked and allow changes in SLA Domain assignment for linked objects.

- There is a single argument of type ManageProtectionForLinkedObjectsInput.
- Returns CreateOnDemandJobReply.
### migratefusioncomputemount
Migrate a FusionCompute Live Mount to another datastore

Supported in v9.6+
Run storage migration to relocate a FusionCompute Live Mount into another datastore.

- There is a single argument of type MigrateFusionComputeMountInput.
- Returns AsyncRequestStatus.
### migratevmdatastore
Migrate datastore of a Live Mount

Supported in v9.4+
Triggers a datastore migration job to migrate the datastore of a Hyper-V virtual machine Live Mount.

- There is a single argument of type MigrateVmDataStoreInput.
- Returns AsyncRequestStatus.
### modifydistributionlistdigestbatch
Overwrites the distribution list digests identified by each entry's digestId. IDs not found in the caller's organization are skipped without error.

- There is a single argument of type ModifyDistributionListDigestBatchInput.
- Returns System.String.
### modifyeventdigestbatch
Overwrites the event digests identified by each entry's digestId; use updateEventDigest to apply one setting to many recipients. IDs not found in the caller's organization are skipped without error.

- There is a single argument of type ModifyEventDigestBatchInput.
- Returns System.String.
### modifyidentityprovider
Modify an existing identity provider.

- There is a single argument of type ModifyIdentityProviderInput.
- Returns System.String.
### modifyipmi
Modify IPMI settings

Supported in v5.0+
modify IPMI settings.

- There is a single argument of type ModifyIpmiInput.
- Returns ModifyIpmiReply.
### mountdisk
Mounts disks from a snapshot onto the given workload.

- There is a single argument of type MountDiskInput.
- Returns MountDiskReply.
### notificationforgetlicense
Send notification when the user clicks on the Get License button.

- There is a single argument of type NotificationForGetLicenseInput.
- Returns NotificationForGetLicenseReply.
### patchfusioncomputevm
Patch FusionCompute virtual machine

Supported in v9.6+
Patch a FusionCompute virtual machine with specified properties.

- There is a single argument of type PatchFusionComputeVmInput.
- Returns System.String.
### patchmysqlinstance
Update properties of the MySQL instance

Supported in v9.3+
Start an asynchronous job to update the properties of the MySQL Instance.

- There is a single argument of type PatchMysqldbInstanceInput.
- Returns PatchMysqldbInstanceResponse.
### pitrestoremysqlinstance
Point-in-time recovery of the specified MySQL instance to host

Supported in v9.4+
Initiates a job to export the data and log snapshot to the given host. The GET /mysqldb/instance/request/{id} endpoint can be used to monitor the progress of the job.

- There is a single argument of type PitRestoreMysqldbInstanceInput.
- Returns PitRestoreMysqldbInstanceResponse.
### provisionclouddirectcloudvm
ProvisionCloudDirectCloudVm provisions a NAS Cloud Direct virtual machine
in a public cloud environment and returns the provisioning details.

- There is a single argument of type ProvisionCloudDirectCloudVmInput.
- Returns ProvisionCloudDirectCloudVmReply.
### provisionclouddirectcontainer
ProvisionCloudDirectContainer returns the NAS Cloud Direct container
image and the enrollment data to run it with.

- There is a single argument of type ProvisionCloudDirectContainerInput.
- Returns ProvisionCloudDirectContainerReply.
### recoverclouddirectmultipaths
NAS Cloud Direct MultiPaths Recovery.

- There is a single argument of type RecoverCloudDirectMultiPathsInput.
- Returns AsyncRequestStatus.
### recoverclouddirectnasshare
NAS Cloud Direct share recovery.

- There is a single argument of type RecoverCloudDirectNasShareInput.
- Returns AsyncRequestStatus.
### recoverclouddirectpath
Cloud Direct Path Recovery.

- There is a single argument of type RecoverCloudDirectPathInput.
- Returns AsyncRequestStatus.
### recoverdevopsrepository
Recover DevOps repository.

- There is a single argument of type RecoverDevOpsRepositoryInput.
- Returns RecoverDevOpsRepositoryReply.
### recoveroktatenant
RecoverOktaTenant initiates recovery of an Okta tenant from a snapshot.

- There is a single argument of type RecoverOktaTenantInput.
- Returns RecoverOktaTenantReply.
### refreshdevopsorganizations
RefreshDevOpsOrganizations triggers a refresh of the specified
DevOps organizations to sync their data with the RSC.

- There is a single argument of type RefreshDevOpsOrganizationsInput.
- Returns RefreshDevOpsOrganizationsReply.
### refreshdomain
Starts an on-demand refresh of an Active Directory domain; track it with activeDirectoryAsyncRequestStatus.

- There is a single argument of type RefreshDomainInput.
- Returns AsyncRequestStatus.
### refreshfusioncomputevrm
Refresh the FusionCompute VRM metadata

Supported in v9.6+
Create a job to refresh the metadata for the specified FusionCompute VRM instance.

- There is a single argument of type RefreshFusionComputeVrmInput.
- Returns AsyncRequestStatus.
### refreshglobalmanagerconnectivitystatus
Refreshes the global manager connectivity status of the Rubrik cluster.

- There is a single argument of type System.String.
- Returns GlobalManagerConnectivity.
### refreshmysqlinstance
Refresh MySQL instance metadata

Supported in v9.3+
Initiates a job to refresh metadata of a MySQL instance object. The GET /mysqldb/instance/request/{id} endpoint can be used to monitor the progress of the job.

- There is a single argument of type RefreshMysqldbInstanceInput.
- Returns AsyncRequestStatus.
### registerproductinterest
RegisterProductInterest records that the caller has expressed interest
in a Rubrik product (a CTA click). Returns void via the EMPTY_VALUE
transform -- the auto-increment row id stays internal. Best-effort
email notification is dispatched server-side; failure does not fail
the mutation.

- There is a single argument of type RegisterProductInterestInput.
- Returns System.String.
### removedisk
Marks the disk removed and updates cluster metadata.

- There is a single argument of type RemoveDiskInput.
- Returns ResponseSuccess.
### removeemaildomainallowlistentries
Remove entries from the email domain allowlist.

- There is a single argument of type RemoveEmailDomainAllowlistEntriesInput.
- Returns System.String.
### removeinventoryworkloads
Remove account level inventory workloads.

- There is a single argument of type RemoveInventoryWorkloadsInput.
- Returns System.Boolean.
### removenodeforreplacement
Remove a node for replacement.

- There is a single argument of type RemoveNodeForReplacementInput.
- Returns RemoveNodeForReplacementReply.
### removeprivateendpointlist
Removes a private endpoint connection from a Rubrik Cloud Vault Azure
location. The Rubrik cluster can then no longer reach the Rubrik-hosted
storage account over that private link.

- There is a single argument of type RemovePrivateEndpointConnectionInput.
- Returns System.String.
### removeproxyconfig
Delete existing proxy configuration

Supported in v5.0+
Delete an existing proxy that was configured.

- There is a single argument of type RemoveProxyConfigInput.
- Returns ResponseSuccess.
### removeuploadrecord
Remove the upload record from the database.

- There is a single argument of type RemoveUploadRecordInput.
- Returns RemoveUploadRecordReply.
### removevlans
Delete cluster VLAN(s).

- There is a single argument of type RemoveVlansInput.
- Returns RemoveVlansReply.
### reopensupportcase
ReopenSupportCase reopens a support case with a required comment.

- There is a single argument of type ReopenSupportCaseInput.
- Returns ReopenSupportCaseReply.
### reseedlogshippingsecondary
Reseed a secondary database.

- There is a single argument of type ReseedLogShippingSecondaryInput.
- Returns AsyncRequestStatus.
### resetallorguserspasswords
Used by the administrator to reset passwords for all users in the organization.

- The resetallorguserspasswords subcommand takes no arguments.
- Returns System.String.
### resetpasskeys
Removes all registered passkeys for the given users in the caller's account, so they must register new
ones.

- There is a single argument of type ResetPasskeysInput.
- Returns ResetPasskeysReply.
### resetuserspasswordswithuserids
Used by the administrator to reset passwords for selected users in the organization.

- There is a single argument of type ResetUsersPasswordsWithUserIdsInput.
- Returns System.String.
### resizedisk
Resize the disk and updates cluster metadata.

- There is a single argument of type ResizeDiskInput.
- Returns ResponseSuccess.
### resolveanomaly
Resolve an anomaly.

- There is a single argument of type ResolveAnomalyInput.
- Returns System.String.
### resolvevolumegroupsconflict
Marks that the user has resolved that there are no conflicting volume groups on the host where this Exchange server exists

Supported in v8.0+
Marks that the user has resolved that there are no conflicting volume groups on the host where this Exchange server exists.

- There is a single argument of type ResolveVolumeGroupsConflictInput.
- Returns RequestSuccess.
### resumerecovery
Resumes a paused recovery and returns nothing. Follow the recovery with
recoveries.

- There is a single argument of type ResumeRecoveryInput.
- Returns System.String.
### retrybackup
Initiates retry for a failed job.

- There are 2 arguments.
    - backupObjects - list of BackupObjects: Retry backup for the objects.
    - backupRunConfig - BackupRunConfig: The configuration of the backup operation.
- Returns RetryBackupResp.
### retrydownloadpackagejob
Retry the previous failed download package CDM job.

- There is a single argument of type System.String.
- Returns DownloadPackageReply.
### revokeallorgroles
Revoke all roles of the current organization from the specified users and groups.

- There is a single argument of type RevokeAllOrgRolesInput.
- Returns System.String.
### runcustomanalyzer
Runs a custom analyzer against sample content and returns the matches.

- There is a single argument of type RunCustomAnalyzerInput.
- Returns RunCustomAnalyzerReply.
### schedulebulkcertrotation
Schedules rotation of the given Rubrik Backup Service certificates and returns nothing. Check readiness
first with runCertificateRotationPrechecks.

- There is a single argument of type ScheduleBulkCertRotationInput.
- Returns System.String.
### scheduleupgradebatchjob
Schedule an upgrade job in batch.

- There are 6 arguments.
    - listClusterUuid - list of System.Strings: Specifies the list of cluster UUIDs.
    - mode - System.String: Specifies the upgrade mode.
    - action - ActionType: Specifies the upgrade action.
    - version - System.String: Specifies the Rubrik CDM upgrade tarball version.
    - scheduleAt - DateTime: Specifies the ISO8601 timestamp string.
    - context_tag - System.String: Specifies the Context tag.
- Returns list of UpgradeJobReplyWithUuids.
### setadforesttransitionaccountsetting
Switches the account between the forest-based and the domain-based Active Directory inventory. Check readiness
first with validateAdForestTransition.

- There is a single argument of type System.Boolean.
- Returns System.String.
### setanalyzerrisks
Set risk for analyzers.

- There is a single argument of type SetAnalyzerRisksInput.
- Returns SetAnalyzerRisksReply.
### setbrandlogo
Sets the logo shown in RSC for the account, from a base64-encoded image and an optional link URL. An empty
image removes the logo, as deleteBrandLogo does.

- There is a single argument of type SetBrandLogoInput.
- Returns SetBrandLogoReply.
### setbundleapprovalstatus
Sets the approval status of an Exocompute container image bundle.

- There is a single argument of type SetBundleApprovalStatusInput.
- Returns System.String.
### setcephsettings
Set the Ceph settings for an OpenStack Availability Zone

Supported in v9.5+
Set the Ceph storage settings for an OpenStack Availability Zone. Accepts multiple settings.

- There is a single argument of type SetCephSettingsInput.
- Returns SetCephSettingsReply.
### setclouddirectnamespaceoverride
SetCloudDirectNamespaceOverride is used to override properties of a
namespace already added to the NCD cluster.

- There is a single argument of type SetCloudDirectNamespaceOverrideInput.
- Returns System.String.
### setclouddirectshareexclusions
Sets exclusions to a specific share.

- There is a single argument of type SetCloudDirectShareExclusionsInput.
- Returns System.String.
### setclouddirectsystemoverride
SetCloudDirectSystemOverride is used to override properties of a
system already added to the NCD cluster.

- There is a single argument of type SetCloudDirectSystemOverrideInput.
- Returns System.String.
### setcoordinatorlabels
SetCoordinatorLabels replaces the coordinator labels
for virtual machines on a Cloud Direct cluster.

- There is a single argument of type SetCoordinatorLabelsInput.
- Returns SetCoordinatorLabelsReply.
### setcustomertags
Sets customer-specified tags and the value whether the resource tags should be overridden by customer-specified tags for a given cloud type.

- There is a single argument of type SetCustomerTagsInput.
- Returns System.String.
### setdatastorefreespacethresholds
Set datastore freespace thresholds.

- There is a single argument of type SetDatastoreFreespaceThresholdsInput.
- Returns SetDatastoreFreespaceThresholdsReply.
### setfederatedloginstatus
Turns federated sign-in on or off for the caller's account.

- There is a single argument of type FederatedLoginStatusInput.
- Returns System.Boolean.
### setipwhitelistenabled
Enable or disable the IP allowlist for the given organization.

- There is a single argument of type System.Boolean.
- Returns System.Boolean.
### setipwhitelistsetting
Update the IP allowlist settings for the account.

- There is a single argument of type SetIpWhitelistSettingInput.
- Returns System.String.
### setisidentitysecurityroleassignmentcomplete
Set the IR room configuration.

- There is a single argument of type System.Boolean.
- Returns System.String.
### setmfasetting
Update the MFA settings for the account.
Return true when the operation succeeds.

- There is a single argument of type SetMfaSettingInput.
- Returns System.Boolean.
### setobjectbackupwindows
Sets a single object-level backup window override on a batch of
managed objects. The same backup window group from the input is
applied to every object identified by `objectIds` as an override of
the SLA-level window. When the input's `backupWindowGroup` is unset,
any existing object-level override on the listed objects is cleared.

- There is a single argument of type SetObjectBackupWindowsInput.
- Returns System.String.
### setobjectstagsassignment
Replace the complete set of tags assigned to the specified objects.
Each object ends up assigned to exactly the tags listed in the request;
any tag currently assigned to an object but absent from the request is
unassigned from it.

- There is a single argument of type SetObjectsTagsAssignmentInput.
- Returns System.String.
### setpasskeyconfig
Sets the passkey sign-in configuration for the caller's organization. Set deletePasskeys to true to also
remove the registered passkeys of any type that was allowed and is now disallowed.

- There is a single argument of type SetPasskeyConfigInput.
- Returns SetPasskeyConfigReply.
### setprivatecontainerregistry
Sets the Private Container Registry (PCR) details for an Exocompute cloud account. Updates the details if the registry already exists and creates a new entry if it does not exist.

- There is a single argument of type SetPrivateContainerRegistryInput.
- Returns System.String.
### setselfserverollingupgrade
Sets the rolling upgrade enabled setting for the account.

- There is a single argument of type SetSelfServeRollingUpgradeInput.
- Returns SetSelfServeRollingUpgradeReply.
### settempserviceprovider
Sets a temporary SAML service provider for the caller's account so a new SSO certificate setup can be
tested before it replaces the active one.

- There is a single argument of type SetTempServiceProviderInput.
- Returns System.String.
### settotpconfig
Setup TOTP configuration for a user. Return true when the operation succeeds.

- There is a single argument of type SetTotpConfigInput.
- Returns System.Boolean.
### setupcdmtotp
Configure the TOTP secret for the given user

Supported in v5.3+
Use this endpoint to configure the time-based one time password (TOTP) secret for a specified user account. The endpoint replaces an existing secret with the new one. The Rubrik cluster checks the secret against a one time password (OTP) to ensure validity.

- There is a single argument of type SetupCdmTotpInput.
- Returns System.String.
### setupdisk
Setup an unformatted disk.

- There is a single argument of type SetupDiskInput.
- Returns DiskInfo.
### setupgradetype
Sets upgrade type of a cluster.

- There is a single argument of type SetUpgradeTypeInput.
- Returns SetUpgradeTypeReply.
### setuserleveltotpenforcement
Update the user-level TOTP enforcement for given users. Return true when the operation succeeds.

- There is a single argument of type SetUserLevelTotpEnforcementInput.
- Returns System.Boolean.
### setusersessionmanagementconfig
Update the session management configurations for the user account.

- There is a single argument of type SetUserSessionManagementConfigInput.
- Returns SetUserSessionManagementConfigReply.
### setusersetting
Set user-specific settings.

- There are 2 arguments.
    - userSetting - UserSettingInputType: Settings to add for a specific user.
    - isOrgSpecificSetting - System.Boolean: Specifies whether the setting has been scoped to the tenant organization.
- Returns UserSetting.
### setworkloadalertsetting
Enable/disable alerts for given workload on given cluster.

- There is a single argument of type SetWorkloadAlertSettingInput.
- Returns SetWorkloadAlertSettingReply.
### startcrawl
Endpoints for ODC
Start a crawl.

- There are 5 arguments.
    - name - System.String: Name of the crawl.
    - resources - list of ResourceInputs: Resources to include in the crawl.
    - analyzerGroups - list of AnalyzerGroupInputs: Analyzer groups to run during the crawl. Mutually
exclusive with dataCategoryIds: exactly one of the two must be supplied.
    - extWhiteList - list of System.Strings: External whitelist entries for the crawl.
    - dataCategoryIds - list of System.Strings: Data category IDs to scan. Mutually exclusive with
analyzerGroups.
- Returns StartCrawlReply.
### startdownloadpackagebatchjob
Starts CDM job to download installer package in batch.

- There are 5 arguments.
    - listClusterUuid - list of System.Strings: Specifies the list of cluster UUIDs.
    - downloadVersion - System.String: Specifies the Rubrik CDM download package version.
    - packageUrl - System.String: Specifies the Rubrik CDM upgrade package URL.
    - md5checksum - System.String: Specifies the MD5CheckSum of the Rubrik CDM installer package.
    - size - System.Int64: Specifies the size in bytes of the Rubrik CDM package.
- Returns list of DownloadPackageReplyWithUuids.
### startexportrdsinstancejob
Starts a job that exports an RDS or Aurora database to a new instance,
from a snapshot or a point in time, or writes the snapshot data to an S3
bucket.

- There is a single argument of type StartExportRdsInstanceJobInput.
- Returns AsyncJobStatus.
### startfetchcdmrbacconfigjob
Starts a job that copies a Rubrik cluster's role-based access control (RBAC) configuration
into Rubrik Security Cloud, where cdmUsersForMigration, cdmRolesForMigration, and
cdmSSOGroupsForMigration read it. Returns nothing.

- There is a single argument of type StartFetchCdmRbacConfigJobInput.
- Returns System.String.
### startgithubappsetup
Starts the GitHub App setup flow for the specified organization and app
purposes. This is step 1 of the 3-step GitHub App registration flow:

Step 1: Call startGitHubAppSetup -- returns a session ID, the current app
status for each requested purpose, and setup info. If the app
status is NOT_REGISTERED or MISSING_LATEST_PERMISSIONS, the
response includes a GitHub App manifest (JSON) and a create_url.
The manifest contains the app name, homepage URL, visibility
setting, and the required GitHub permissions. Before submitting
the manifest, add two additional fields:
- setup_url: The URL where GitHub redirects users after they
install the app. GitHub appends the installation_id as a query
parameter to this URL.
- redirect_url: The URL where GitHub redirects after the app is
created. GitHub appends the setup code as a query parameter
to this URL.
Then POST the manifest to the create_url to begin app creation
on GitHub (see GitHubAppRegistrationInfo for details).
Step 2: Call completeGitHubAppRegistration -- after the user approves the
app on GitHub, pass the returned setup code along with the
session ID to exchange it for app credentials. Returns an
installation URL.
Step 3: Call completeGitHubAppInstallation -- after the user installs the
app on their GitHub organization, pass the installation ID along
with the session ID to finalize the setup.

- There is a single argument of type StartGitHubAppSetupInput.
- Returns StartGitHubAppSetupReply.
### startinplacedatamasking
Initiates an asynchronous job to permanently mask sensitive field values in a
live Salesforce organization using the specified masking template.

Warning: This operation is irreversible and modifies production Salesforce
data directly. It is distinct from restore-time masking, which masks a copy.

Requires the Salesforce data masking feature to be enabled.

- There is a single argument of type StartInPlaceDataMaskingInput.
- Returns StartInPlaceDataMaskingReply.
### startmigratecdmrbacconfigjob
Starts a job that creates matching role-based access control (RBAC) configuration in Rubrik
Security Cloud from the configuration copied from a Rubrik cluster. Returns nothing.

- There is a single argument of type StartMigrateCdmRbacConfigJobInput.
- Returns System.String.
### startperiodicupgradeprechecksondemandjob
Starts an on demand periodic upgrade prechecks job in CDM cluster.

- There is a single argument of type System.String.
- Returns PrechecksJobReply.
### startrecovery
Starts a recovery from a saved recovery plan, or an ad hoc cyber
recovery, and returns its recoveryId. Follow it with recoveries or
allWorkloadsRecoveryInfo.

- There is a single argument of type StartRecoveryInput.
- Returns StartRecoveryReply.
### startrscppackagedownload
Downloads an uploaded RSC-P appliance upgrade package onto the appliance
host and stages it.

- There is a single argument of type StartRscpPackageDownloadInput.
- Returns StartRscpPackageDownloadReply.
### startrscpupgrade
Starts an upgrade of the RSC-P appliance.

- There is a single argument of type StartRscpUpgradeInput.
- Returns StartRscpUpgradeReply.
### startsalesforceobjectsunarchive
Initiates an asynchronous job to restore selected archived records -- and their
archived related children for the selected child object types --
back to a target Salesforce org.

- There is a single argument of type StartSalesforceObjectsUnarchiveInput.
- Returns StartSalesforceObjectsUnarchiveReply.
### startsalesforcepermissionassessment
Initiates an asynchronous job to run an on-demand permission assessment for
the specified Salesforce organization.

- There is a single argument of type StartSalesforcePermissionAssessmentInput.
- Returns StartSalesforcePermissionAssessmentReply.
### startupgradebatchjob
Starts cdm upgrades instantly, monitors the upgrade until terminal state is reached.

- There are 5 arguments.
    - listClusterUuid - list of System.Strings: Specifies the list of cluster UUIDs.
    - mode - System.String: Specifies the upgrade mode.
    - action - ActionType: Specifies the upgrade action.
    - version - System.String: Specifies the Rubrik CDM upgrade tarball version.
    - context_tag - System.String: Specifies the Context tag.
- Returns list of UpgradeJobReplyWithUuids.
### startvolumegroupmount
Initiate a live mount for a given Volume Group snapshot

Supported in v5.0+
Create a live mount request for a Volume Group snapshot.

- There is a single argument of type StartVolumeGroupMountInput.
- Returns AsyncRequestStatus.
### stopjobinstancefromeventseries
Send a request to stop a job instance with the event series ID. If
successful, stop process for the job instance is initiated, and the job
instance is terminated asynchronously in the background.

- There is a single argument of type StopJobInstanceFromEventSeriesInput.
- Returns System.String.
### submittprrequest
Submits a quorum authorization (two-person rule) request for approval.

- There is a single argument of type SubmitTprRequestInput.
- Returns System.String.
### supportportallogin
Log in to the Rubrik Support portal using username and password.

- There is a single argument of type SupportPortalLoginInput.
- Returns SupportPortalLoginReply.
### switchproducttoonboardingmode
Moves an M365 organization product from day-to-day mode to onboarding mode.

- There is a single argument of type SwitchProductToOnboardingModeInput.
- Returns System.String.
### triggerblimigration
Starts blob-level immutability migration for the given Rubrik Cloud Vault
Azure locations. Each location is paused during migration. Locations
that use unified encryption, or whose migration is already in progress
or done, are skipped. Follow progress with rcvAzureBliMigrationDetails.

- There is a single argument of type TriggerBliMigrationInput.
- Returns TriggerBliMigrationReply.
### triggercloudcomputeconnectivitycheck
Starts a background check of cloud compute connectivity for an archival location on a Rubrik cluster. Follow it with checkCloudComputeConnectivityJobProgress.

- There is a single argument of type TriggerCloudComputeConnectivityCheckInput.
- Returns AsyncRequestStatus.
### triggerexocomputehealthcheck
Starts an on-demand Exocompute health check; read the results with
exocomputeHealthChecks.

- There is a single argument of type TriggerExocomputeHealthCheckInput.
- Returns TriggerExocomputeHealthCheckReply.
### unassignclouddirectcopyschedule
UnassignCloudDirectCopySchedule removes share-to-schedule links by
assignment identifier. The result reports the outcome for each assignment.

- There is a single argument of type UnassignCloudDirectCopyScheduleInput.
- Returns UnassignCloudDirectCopyScheduleReply.
### unassignobjectsfromtag
Unassign objects from a tag.

- There is a single argument of type UnassignObjectsFromTagInput.
- Returns System.String.
### uninstallgithubapp
Uninstalls a GitHub App for the specified organization and permission group.

- There is a single argument of type UninstallGitHubAppInput.
- Returns System.String.
### uninstalliofilter
Uninstall the Rubrik ioFilter from the VMware cluster with a specific ID

Supported in v5.1+
Uninstall the Rubrik ioFilter from the VMware cluster with a specific ID. The cluster must be in maintenance mode to uninstall the ioFilter successfully. The vCenter of the VMware compute cluster must be of version 6.7 and above.

- There is a single argument of type UninstallIoFilterInput.
- Returns RequestSuccess.
### unlockusersbyadmin
Specifies the endpoint through which the admin can unlock the user accounts.

- There is a single argument of type UnlockUsersByAdminInput.
- Returns System.String.
### unmountdisk
Unmounts the selected disks mounted from snapshots.

- There is a single argument of type UnmountDiskInput.
- Returns System.String.
### updateaccountowner
Updates the account owner.

- There is a single argument of type System.String.
- Returns System.Boolean.
### updateadgroup
Update the AD group display name, and it's filter attribute spec.

- There is a single argument of type UpdateAdGroupInput.
- Returns System.String.
### updateagentdeploymentsetting
Change the Rubrik Backup Service deployment setting

Supported in v5.0+
Modify the global setting for automatic deployment of the Rubrik Backup Service to virtual machines.

- There is a single argument of type UpdateVmAgentDeploymentSettingInput.
- Returns AgentDeploymentSettings.
### updateagentdeploymentsettinginbatch
Change the Rubrik Backup Service deployment setting in batch.

- There is a single argument of type UpdateAgentDeploymentSettingInBatchInput.
- Returns UpdateAgentDeploymentSettingInBatchReply.
### updateagentdeploymentsettinginbatchnew
Change the Rubrik Backup Service deployment setting in a batch.

- There is a single argument of type UpdateAgentDeploymentSettingInBatchNewInput.
- Returns UpdateAgentDeploymentSettingInBatchNewReply.
### updateauthdomainusershiddenstatus
Update the hidden status for the given auth domain users.

- There is a single argument of type UpdateAuthDomainUsersHiddenStatusInput.
- Returns System.String.
### updatebackupthrottlesetting
Update backup throttle setting.

- There is a single argument of type UpdateBackupThrottleSettingInput.
- Returns UpdateBackupThrottleSettingReply.
### updatebackuptriggerforworkloads
Sets how backups are triggered for workloads of one type on a Rubrik cluster running version 9.4 or later.

- There is a single argument of type UpdateBackupTriggerForWorkloadsInput.
- Returns System.String.
### updatebaddiskledstatus
Find bad disk of a node in the CDM cluster.

- There is a single argument of type UpdateBadDiskLedStatusInput.
- Returns UpdateBadDiskLedStatusReply.
### updatecdmuser
Updates an existing local user on a Rubrik cluster. Only administrators can call it.

- There is a single argument of type UpdateCdmUserInput.
- Returns UpdateCdmUserReply.
### updateclouddirectcopyschedule
UpdateCloudDirectCopySchedule updates an existing copy schedule. Only the
fields set in the request are changed; fields left unset keep their
current value. A schedule's target type and frequency unit cannot be
changed after it is created. Editing a schedule requires quorum
authorization approval.

- There is a single argument of type UpdateCloudDirectCopyScheduleInput.
- Returns UpdateCloudDirectCopyScheduleReply.
### updateclouddirectkerberoscredential
UpdateCloudDirectKerberosCredential updates an existing Kerberos credential for NCD systems.

- There is a single argument of type UpdateCloudDirectKerberosCredentialInput.
- Returns UpdateCloudDirectKerberosCredentialReply.
### updateconfiguredgroup
Update the configuration, name, or deletion status of a configured group.

- There is a single argument of type UpdateConfiguredGroupInput.
- Returns System.String.
### updatecustomanalyzer
Update a custom analyzer.

- There is a single argument of type CreateCustomAnalyzerInput.
- Returns Analyzer.
### updatecustomdatatype
Update a custom data type.

- There is a single argument of type UpdateCustomDataTypeInput.
- Returns UpdateCustomDataTypeReply.
### updatecustomerapppermissions
Updates the Azure app for the specified account with specified permissions in an idempotent manner.

- There is a single argument of type UpdateCustomerAppPermissionsInput.
- Returns UpdateCustomerAppPermissionsReply.
### updatecustomintelfeed
Update custom intel feed.

- There is a single argument of type UpdateCustomIntelFeedInput.
- Returns System.String.
### updatedistributionlistdigest
Creates or updates the distribution list digest named digestName for each user in recipientUserIds, matched by recipient and name; digestId is not used. Returns the saved digests.

- There is a single argument of type UpdateDistributionListDigestInput.
- Returns UpdateDistributionListDigestReply.
### updatednsserversandsearchdomains
Update cluster DNS servers and search domains.

- There is a single argument of type UpdateDnsServersAndSearchDomainsInput.
- Returns ResponseSuccess.
### updatedocumenttype
Update a document type with the specified details.

- There is a single argument of type UpdateDocumentTypeInput.
- Returns UpdateDocumentTypeReply.
### updateemaildomainallowlistentry
Update an existing entry in the email domain allowlist.

- There is a single argument of type UpdateEmailDomainAllowlistEntryInput.
- Returns System.String.
### updateeventdigest
Creates or updates the event digest named digestName for each user in recipientUserIds, matched by recipient and name; digestId is not used. Email addresses are rejected; use updateDistributionListDigest for those.

- There is a single argument of type UpdateEventDigestInput.
- Returns UpdateEventDigestReply.
### updatefeed
Updates properties of the feed.

- There is a single argument of type UpdateFeedInput.
- Returns System.String.
### updatefloatingips
Modify the list of cluster IPs

Supported in v5.0+
Modify the list of cluster IPs.

- There is a single argument of type UpdateFloatingIpsInput.
- Returns UpdateFloatingIpsReply.
### updatefusioncomputemount
Power a FusionCompute Live Mount on and off

Supported in v9.6+
Power a specified FusionCompute Live Mount virtual machine on or off. Pass **_true_** to power the virtual machine on and pass **_false_** to power the virtual machine off.

- There is a single argument of type UpdateFusionComputeMountInput.
- Returns UpdateFusionComputeMountReply.
### updatefusioncomputeunmounttime
Update the scheduled unmount time of a FusionCompute Live Mount. If no scheduled unmount job exists, a new one is created at the specified time.

- There is a single argument of type UpdateFusionComputeUnmountTimeInput.
- Returns System.String.
### updatefusioncomputevrm
Update FusionCompute VRM instance

Supported in v9.6+
Update the metadata and configs of the specified FusionCompute VRM instance object.

- There is a single argument of type UpdateFusionComputeVrmInput.
- Returns UpdateFusionComputeVrmReply.
### updateguestcredential
Update guest OS credentials.

- There is a single argument of type UpdateGuestCredentialInput.
- Returns UpdateGuestCredentialReply.
### updateimageclassificationconfig
Update image classification configuration and return the updated Rubrik cluster.

- There is a single argument of type UpdateImageClassificationConfigInput.
- Returns UpdateImageClassificationConfigReply.
### updateinsightstate
Toggle the dismissed state of an insight.

- There is a single argument of type UpdateInsightStateInput.
- Returns UpdateInsightStateReply.
### updateiocstatus
Update IOC status.

- There is a single argument of type list of UpdateIocStatusInputs.
- Returns System.String.
### updateipwhitelist
Update the IP allowlist for the given organization.

- There are 2 arguments.
    - whitelistMode - WhitelistModeEnum: The mode of the IP allowlist.
    - ipCidrs - list of System.Strings: The list of IP addresses in the allowlist.
- Returns System.Boolean.
### updateipwhitelistentry
Update an entry in the IP allowlist.

- There is a single argument of type UpdateIpWhitelistEntryInput.
- Returns System.String.
### updatekmipserver
Updates a KMIP (Key Management Interoperability Protocol) server on the given Rubrik
clusters. The change is scheduled and the reply always reports it as pending.

- There is a single argument of type UpdateKmipServerInput.
- Returns UpdateKmipServerReply.
### updatelambdasettings
Updates the anomaly detection settings for the account.

- There are 3 arguments.
    - anomalyThreshold - System.Single: Probability threshold for anomaly detector.
    - ransomwareThreshold - System.Single: Probability threshold for ransomware detector.
    - isAnomalyAlertEnabled - System.Boolean: Flag to represent if alert on anomaly workload is enabled.
- Returns LambdaSettings.
### updatelockoutconfig
Used by the administrator to update the account lockout settings for an organization.

- There is a single argument of type UpdateLockoutConfigInput.
- Returns UpdateLockoutConfigReply.
### updatemanagedidentitiesasync
Async transition of Azure Cloud Cluster to managed identities.

- There is a single argument of type UpdateManagedIdentitiesAsyncInput.
- Returns CcProvisionJobReply.
### updatemanualkmsmapping
Verifies each account's gateway KMS key and finalizes its manual KMS
key-sharing mapping.

- There is a single argument of type UpdateManualKmsMappingInput.
- Returns UpdateManualKmsMappingReply.
### updatenetworkthrottle
Updates a network throttle on a Rubrik cluster. Values not given are left unchanged.

- There is a single argument of type UpdateNetworkThrottleInput.
- Returns UpdateNetworkThrottleReply.
### updateoktaorganisation
Update Okta organization details and OAuth app credentials.

- There is a single argument of type UpdateOktaOrganisationInput.
- Returns UpdateOktaOrganisationReply.
### updatepatconfigurations
Replaces the personal access token settings for the caller's organization. Pass 0 for a value to reset it to its
default.

- There is a single argument of type UpdatePatConfigurationsInput.
- Returns System.String.
### updatepredefineddatatype
Update a predefined data type.

- There is a single argument of type UpdatePredefinedDataTypeInput.
- Returns UpdatePredefinedDataTypeReply.
### updateproxmoxenvironment
Update Proxmox environment.

- There is a single argument of type UpdateProxmoxEnvironmentInput.
- Returns UpdateProxmoxEnvironmentReply.
### updateproxyconfig
Update proxy config

Supported in v5.0+
Update proxy config.

- There is a single argument of type UpdateProxyConfigInput.
- Returns UpdateProxyConfigReply.
### updatepurestorageprotectiongroup
Update a Pure Storage protection group

Supported in v9.6+
Update the snapshot consistency mandate of a Pure Storage protection group.

- There is a single argument of type UpdatePureStorageProtectionGroupInput.
- Returns UpdatePureStorageProtectionGroupReply.
### updatepurestorageprotectiongroupvolumeexclusions
Update volume exclusions from snapshots for a Pure Storage protection group

Supported in v9.6+
Exclude or include multiple volumes from snapshot processing for a specific protection group. Accepts a map of volume IDs to their desired exclusion status.

- There is a single argument of type UpdatePureStorageProtectionGroupVolumeExclusionsInput.
- Returns UpdatePureStorageProtectionGroupVolumeExclusionsReply.
### updatereaderlocationmasterkeywithownerlocationkey
Updates a reader archival location's master key to its owner location's
key.

- There is a single argument of type UpdateReaderLocationMasterKeyWithOwnerLocationKeyInput.
- Returns System.String.
### updaterecoveryplanv2
Updates an existing recovery plan.

- There is a single argument of type UpdateRecoveryPlanV2Input.
- Returns UpdateRecoveryPlanV2Reply.
### updaterecoveryschedulev2
Updates the recovery schedule of a recovery plan.

- There is a single argument of type UpdateRecoveryScheduleV2Input.
- Returns System.String.
### updateroleassignments
Replaces RBAC role assignments for the given users and/or groups.
Existing role assignments are overwritten with the provided role IDs.

- There are 3 arguments.
    - userIds - list of System.Strings: List of user IDs.
    - groupIds - list of System.Strings: List of group IDs.
    - roleIds - list of System.Strings: List of role IDs to assign.
- Returns System.Boolean.
### updatersctag
Updates an RSC tag.

- There is a single argument of type UpdateRscTagInput.
- Returns System.String.
### updatesupportcase
Update a support case.

- There is a single argument of type UpdateSupportCaseInput.
- Returns UpdateSupportCaseReply.
### updatesupportuseraccess
Updates a Rubrik Support representative's access to the customer's account.

- There is a single argument of type UpdateSupportUserAccessInput.
- Returns System.String.
### updatetprconfiguration
Update TPR configuration.

- There is a single argument of type UpdateTprConfigurationInput.
- Returns System.String.
### updatetunnelstatus
Enable or disable the SSH Tunnel for Support Access

Supported in v5.0+
To be used by Admin to open or close a SSH tunnel for support. When enabling the support tunnel, the node 'id' must be *me* or the current node's 'id', because remote open is not supported. When disabling a support tunnel, the node 'id' can be that of any node in the cluster.

- There is a single argument of type UpdateTunnelStatusInput.
- Returns UpdateTunnelStatusReply.
### updatevlan
Update a VLAN interface on the Rubrik cluster

Supported in v8.0+
Update the configuration of an existing VLAN on the Rubrik cluster. VLAN netmask and IP addresses can be changed.

- There is a single argument of type UpdateVlanInput.
- Returns System.String.
### updatevolumegroup
Update Volume Group properties

Supported in v5.3+
Patch Volume Group with specified properties.

- There is a single argument of type UpdateVolumeGroupInput.
- Returns UpdateVolumeGroupReply.
### updatewhitelistedanalyzers
Update whitelisted analyzers for a path.

- There are 5 arguments.
    - stdPath - System.String: The standard path of the directory to browse.
    - snappableFid - System.String: Identifier of the object the path belongs to.
    - snapshotFid - System.String: Identifier of the snapshot the path belongs to.
    - analyzerIds - list of System.Strings: Identifiers of the analyzers to whitelist on the path.
    - runAsync - System.Boolean: Determines whether to run this asynchronously.
- Returns System.String.
### upgradeiofilter
Upgrade the Rubrik ioFilter for the VMware cluster with a specific ID

Supported in v5.1+
Upgrade the Rubrik ioFilter for a VMware cluster with a specific ID. The cluster must be in maintenance mode to upgrade the ioFilter successfully. The vCenter of the VMware compute cluster must be of version 6.7 and above.

- There is a single argument of type UpgradeIoFilterInput.
- Returns RequestSuccess.
### upgradetorsc
Converts a legacy account to a Rubrik Security Cloud (RSC) account.

- The upgradetorsc subcommand takes no arguments.
- Returns System.String.
### validateandcreateoktaorg
Validates Okta credentials and creates organization setup session.

- There are 3 arguments.
    - domain - System.String: Okta domain (e.g., company.okta.com).
    - clientId - System.String: Okta client ID for API access.
    - clientSecret - System.String: Okta client secret for API access.
- Returns ValidateAndCreateOktaOrgResponse.
### validateandsavecustomerkmsinfo
Validates and saves the customer's KMS (Key Management Service) information.

- There is a single argument of type ValidateAndSaveCustomerKmsInfoInput.
- Returns ValidateAndSaveCustomerKmsInfoReply.
### vmmakeprimary
Make this cluster the primary for agents on a set of VMs

Supported in v6.0+
Migrate the primary cluster with which the agent is able to communicate. For disaster recovery when migrating everything over from another cluster, the /host/make_primary endpoint can be used with the oldPrimaryClusterUuid parameter.

- There is a single argument of type VmMakePrimaryInput.
- Returns AsyncRequestStatus.
### warmsearchcache
Warms the search cache for an O365 workload.

- There is a single argument of type WarmSearchCacheInput.
- Returns System.Boolean.
### windowsrbsbulkinstall
Bulk install and register RBS on Windows host.

- There is a single argument of type WindowsRbsBulkInstallInput.
- Returns WindowsRbsBulkInstallReply.
