# New-RscMutationAzure
## Subcommands
### addcloudaccount
Add the Azure Subscriptions cloud account for the given feature.

- There is a single argument of type AddAzureCloudAccountInput.
- Returns AddAzureCloudAccountReply.
### addcloudaccountexocomputeconfigurations
Add Exocompute configurations for an Azure Cloud Account.

- There is a single argument of type AddAzureCloudAccountExocomputeConfigurationsInput.
- Returns AddAzureCloudAccountExocomputeConfigurationsReply.
### addcloudaccountwithoutoauth
AzureCloudAccountAddWithoutOAuth allows a way to manually add an Azure
cloud account without performing OAuth.
When adding the subscription via this endpoint, we will skip creation of
any role or assignment and the expectation is that the role is already
created and assigned to the configured app/service principal by the
customer.
Warning: Be very diligent before using this endpoint. We won't be able
to support features like automated Upgrade Permissions and Role Deletion
on subscriptions added via this mechanism.
Add the Azure Subscription cloud account for the given feature without OAuth.

- There is a single argument of type AddAzureCloudAccountWithoutOauthInput.
- Returns AddAzureCloudAccountWithoutOauthReply.
### adddevopscloudaccount
Creates a new Azure DevOps cloud account configuration with backup and
exocompute settings.

- There is a single argument of type AddAzureDevOpsCloudAccountInput.
- Returns System.String.
### adddevopscloudaccountwithoutoauth
Adds one or more Azure DevOps organizations without OAuth. Before
calling this mutation, store your app credentials with
azureSetRubrikCustomerAppForAzureDevops, then run the script returned by
generateAzureDevOpsOnboardingScript against every organization being
added.

- There is a single argument of type AddAzureDevOpsCloudAccountWithoutOauthInput.
- Returns System.String.
### addkeyvaultkms
Add a new Azure Key Vault.

- There is a single argument of type AddAzureKeyVaultKmsInput.
- Returns AddAzureKeyVaultKmsReply.
### addsecureauthkeyvault
Adds an Azure Key Vault connection that signs in with the Rubrik-managed Azure app instead
of a client secret; get the app ID from createOrGetKmsAzureAppId first. The subscription ID
and resource group are required when Rubrik Security Cloud connectivity to the vault is
restricted.

- There is a single argument of type AddSecureAuthAzureKeyVaultInput.
- Returns AddSecureAuthAzureKeyVaultReply.
### backupaddirectory
Backs up the Azure AD directory.

- There is a single argument of type BackupAzureAdDirectoryInput.
- Returns list of CreateOnDemandJobReplys.
### cloudaccountaddwithcustomerappinitiate
Adds an Azure cloud account using your own app's ID and secret instead of
interactive consent; the app assigns roles to the service principal of the
Rubrik multi-tenant app.

- There is a single argument of type AzureCloudAccountAddWithCustomerAppInitiateInput.
- Returns AzureCloudAccountAddWithCustomerAppInitiateReply.
### completeadappsetup
Completes the creation flow for an Azure AD app.

- There is a single argument of type CompleteAzureAdAppSetupInput.
- Returns CompleteAzureAdAppSetupReply.
### completeadappupdate
Completes an update to the Azure AD directory app.

- There is a single argument of type CompleteAzureAdAppUpdateInput.
- Returns System.String.
### completecloudaccountoauth
Complete the Azure OAuth flow and pass the authorization code.

- There is a single argument of type CompleteAzureCloudAccountOauthInput.
- Returns CompleteAzureCloudAccountOauthReply.
### completedevopsoauth
Completes the Azure DevOps OAuth sign-in by passing Rubrik the
authorization code.

- There is a single argument of type CompleteAzureDevOpsOauthInput.
- Returns System.String.
### createaccount
Creates a new Azure cloud account.

- There is a single argument of type CreateAzureAccountInput.
- Returns CloudAccount.
### createautomatictargetmapping
Creates an automatic Azure archival group.

- There is a single argument of type CreateAutomaticAzureTargetMappingInput.
- Returns TargetMapping.
### createcloudnativercvstoragesetting
Creates a Rubrik Cloud Vault storage setting for archiving Azure cloud-native protected objects.

- There is a single argument of type CreateCloudNativeRcvAzureStorageSettingInput.
- Returns CreateCloudNativeRcvAzureStorageSettingReply.
### createcloudnativestoragesetting
Creates a storage setting for archiving Azure cloud-native protected objects.

- There is a single argument of type CreateCloudNativeAzureStorageSettingInput.
- Returns CreateCloudNativeAzureStorageSettingReply.
### createcluster
Create a Rubrik Cloud Cluster on Azure.

- There is a single argument of type CreateAzureClusterInput.
- Returns CcProvisionJobReply.
### createorgetkmsappid
Returns the application ID of the Rubrik-managed Azure app used to connect to Azure Key
Vault without a client secret, creating the app on first use. Use the ID with
addSecureAuthAzureKeyVault.

- The createorgetkmsappid subcommand takes no arguments.
- Returns CreateOrGetKmsAzureAppIdReply.
### createreadertarget
Creates a reader location on a Rubrik cluster for an existing Azure archival location, so the cluster can read and recover data another cluster archived there.

- There is a single argument of type CreateAzureReaderTargetInput.
- Returns Target.
### createsaasappaad
Creates or gets the per-account Rubrik SaaS Azure AD application.

- The createsaasappaad subcommand takes no arguments.
- Returns CreateAzureSaasAppAadReply.
### createtarget
Creates an Azure archival target on the Rubrik cluster.

- There is a single argument of type CreateAzureTargetInput.
- Returns Target.
### deleteaddirectory
Deletes an Azure AD directory.

- There is a single argument of type DeleteAzureAdDirectoryInput.
- Returns CreateOnDemandJobReply.
### deletecloudaccount
Delete the Azure Subscriptions cloud account for the given feature.

- There is a single argument of type DeleteAzureCloudAccountInput.
- Returns DeleteAzureCloudAccountReply.
### deletecloudaccountexocomputeconfigurations
Delete Exocompute configurations for an Azure Cloud Account.

- There is a single argument of type DeleteAzureCloudAccountExocomputeConfigurationsInput.
- Returns DeleteAzureCloudAccountExocomputeConfigurationsReply.
### deletecloudaccountwithoutoauth
AzureCloudAccountDeleteWithoutOAuth allows a way for the customer to
delete Azure cloud account subscriptions that were added manually or via
the SDK, without an OAuth session.
This endpoint can also be used for subscriptions that were added from
the UI (via OAuth), if we want to skip the role deletion. This usecase has
been observed when the subscription has been deleted in Azure or moved to
a separate tenant.
For subscriptions that were added without OAuth, this endpoint should be
used. Along with this, the customer would need to explicitly delete the
role that was created during addition.
Delete the Azure Subscriptions cloud account for the given feature without OAuth.

- There is a single argument of type DeleteAzureCloudAccountWithoutOauthInput.
- Returns DeleteAzureCloudAccountWithoutOauthReply.
### deletedatacentercloudaccount
Deletes an Azure cloud account for data center archival workloads.

- There is a single argument of type DeleteAzureDataCenterAccountInput.
- Returns System.String.
### deletedevopscloudaccount
Deletes an Azure DevOps cloud account and optionally deletes associated
snapshots.

- There is a single argument of type DeleteAzureDevOpsCloudAccountInput.
- Returns System.String.
### deletedevopscloudaccountwithoutoauth
Deletes an Azure DevOps cloud account that was onboarded without OAuth,
and optionally deletes its snapshots. Rubrik does not remove the
permission groups or the Service Principal from your Azure DevOps
organization; remove them in Azure DevOps if they are no longer needed.
When the last organization of a tenant is deleted, the stored app
credentials for that tenant are also deleted.

- There is a single argument of type DeleteAzureDevOpsCloudAccountWithoutOauthInput.
- Returns System.String.
### excludestorageaccountcontainers
Updates the list of containers excluded from protection for the specified storage account.

- There is a single argument of type ExcludeAzureStorageAccountContainersInput.
- Returns System.String.
### getorcreatebyokapp
Gets or creates the per-account Rubrik SaaS Azure application used for Bring
Your Own Key (BYOK) scenarios.

- The getorcreatebyokapp subcommand takes no arguments.
- Returns GetOrCreateByokAzureAppReply.
### mapcloudaccountexocomputesubscription
Map Azure cloud accounts to an Exocompute subscription.

- There is a single argument of type MapAzureCloudAccountExocomputeSubscriptionInput.
- Returns MapAzureCloudAccountExocomputeSubscriptionReply.
### mapcloudaccounttopersistentstoragelocation
Map Azure cloud accounts to a persistent storage location.

- There is a single argument of type MapAzureCloudAccountToPersistentStorageLocationInput.
- Returns MapAzureCloudAccountToPersistentStorageLocationReply.
### oauthconsentcomplete
Completes an OAuth consent flow for Azure resource access.

- There is a single argument of type AzureOauthConsentCompleteInput.
- Returns RequestStatus.
### oauthconsentkickoff
AzureOAuthConsentKickoff starts the first-leg of an Azure OAuth
authorization code flow.

- The oauthconsentkickoff subcommand takes no arguments.
- Returns AzureOauthConsentKickoffReply.
### rekeyarchivallocationmasterkeywithkeyvaultkey
Starts a job that rekeys the master key of an Azure or Rubrik Cloud Vault
Azure archival location with an Azure Key Vault key, and returns the job
ID. The location cannot be a reader location or one that is turned off.
Track progress in archivalLocationEncryptionDetails.

- There is a single argument of type RekeyArchivalLocationMasterKeyWithAzureKeyVaultKeyInput.
- Returns RekeyArchivalLocationReply.
### restoreadobjectswithpasswords
Restores the Azure AD directory with multiple passwords.

- There is a single argument of type RestoreAzureAdObjectsWithPasswordsInput.
- Returns RestoreAzureAdObjectsWithPasswordsReply.
### setcloudaccountcustomerappcredentials
Set credentials for the customer application, for the tenant domain name.

- There is a single argument of type SetAzureCloudAccountCustomerAppCredentialsInput.
- Returns System.Boolean.
### setrubrikcustomerappforazuredevops
Stores or rotates the credentials of your Azure AD app for adding
Azure DevOps organizations without OAuth. This is the first step of
non-OAuth onboarding; the stored credentials apply to every Azure
DevOps organization in the tenant. To rotate the client secret of an
existing app, set shouldReplace to true. Fails if the tenant already has
Azure DevOps organizations added with OAuth.

- There is a single argument of type AzureSetRubrikCustomerAppForAzureDevopsInput.
- Returns System.String.
### startadappsetup
Initiates the Azure AD app creation workflow.

- There is a single argument of type StartAzureAdAppSetupInput.
- Returns StartAzureAdAppSetupReply.
### startadappupdate
Initiates an update to the Azure AD directory app.

- There is a single argument of type StartAzureAdAppUpdateInput.
- Returns StartAzureAdAppUpdateReply.
### startcloudaccountoauth
Initiates a session before doing Azure OAuth flow. If a custom app is configured for the tenant, the client ID of the custom app is returned. Otherwise, the client ID of the default app is returned.

- There is a single argument of type StartAzureCloudAccountOauthInput.
- Returns StartAzureCloudAccountOauthReply.
### startdisablecloudaccountjob
AzureCloudAccountFeatureDisable disables the feature so that cloud accounts
stop using the feature and teardowns anything needed so that after this
feature for the cloud account can be deleted.
The endpoint triggers one job per subscription ID which runs asynchronously
and updates the status of cloud account to Disabled.

- There is a single argument of type StartDisableAzureCloudAccountJobInput.
- Returns BatchAsyncJobStatus.
### startexportlocalvirtualmachinejob
Start an asynchronous job to export an Azure Local Arc virtual machine snapshot
into Azure.

- There is a single argument of type StartExportAzureLocalVirtualMachineJobInput.
- Returns AsyncRequestStatus.
### startexportsqldatabasedbjob
Start a job to export Azure SQL Database. The job creates a new Azure SQL Database with the same properties as that of the instance that is exported.

- There is a single argument of type StartExportAzureSqlDatabaseDbJobInput.
- Returns AsyncJobStatus.
### startexportsqlmanagedinstancedbjob
Start a job to export Azure SQL Managed Instance database. The job creates a new Azure SQL Managed Instance database with the same properties as that of the instance that is exported.

- There is a single argument of type StartExportAzureSqlManagedInstanceDbJobInput.
- Returns AsyncJobStatus.
### startrefreshlocalsubscriptionjob
Starts an on-demand refresh of one Azure Local subscription: runs
cluster discovery and virtual machine discovery for it now instead of
waiting for the next scheduled cycle.

- There is a single argument of type StartRefreshAzureLocalSubscriptionJobInput.
- Returns StartRefreshAzureLocalSubscriptionJobReply.
### unmapcloudaccountexocomputesubscription
Unmap Azure cloud accounts from the mapped Exocompute subscription.

- There is a single argument of type UnmapAzureCloudAccountExocomputeSubscriptionInput.
- Returns UnmapAzureCloudAccountExocomputeSubscriptionReply.
### unmappersistentstoragesubscription
Unmaps the archival location from the subscription.

- There is a single argument of type UnmapAzurePersistentStorageSubscriptionInput.
- Returns System.String.
### updateaccount
Updates an existing Azure cloud account.

- There is a single argument of type UpdateAzureAccountInput.
- Returns CloudAccount.
### updateautomatictargetmapping
Updates an automatic Azure archival group. The ID must belong to an Azure archival group, and an omitted name keeps the current name.

- There is a single argument of type UpdateAutomaticAzureTargetMappingInput.
- Returns TargetMapping.
### updatecloudaccount
Update names of the Azure Subscriptions cloud account and regions for the given feature.

- There is a single argument of type UpdateAzureCloudAccountInput.
- Returns UpdateAzureCloudAccountReply.
### updatecloudnativercvstoragesetting
Updates the name, redundancy, or tier of an existing Rubrik Cloud Vault
Azure storage setting for archiving Azure cloud-native protected objects.
Moving from the Backup tier to the Archive tier can require a Quorum
Authorization policy.

- There is a single argument of type UpdateCloudNativeRcvAzureStorageSettingInput.
- Returns UpdateCloudNativeRcvAzureStorageSettingReply.
### updatecloudnativestoragesetting
Updates an existing storage setting for the archival of Azure cloud
native protected objects.

- There is a single argument of type UpdateCloudNativeAzureStorageSettingInput.
- Returns UpdateCloudNativeAzureStorageSettingReply.
### updateclusterstorageaccountredundancy
Initiates a redundancy conversion for the Azure storage account
associated with the specified cloud cluster.

- There is a single argument of type UpdateAzureClusterStorageAccountRedundancyInput.
- Returns UpdateAzureClusterStorageAccountRedundancyReply.
### updatecustomerapppermissionforsql
Updates the Azure app for the specified account in an idempotent manner to support Azure SQL Database and  Managed Instance Database authentication.

- The updatecustomerapppermissionforsql subcommand takes no arguments.
- Returns System.String.
### updatedevopscloudaccount
Updates backup location, region, and exocompute settings for an
existing Azure DevOps cloud account.

- There is a single argument of type UpdateAzureDevOpsCloudAccountInput.
- Returns System.String.
### updatekeyvaultkms
Update an existing Azure Key Vault.

- There is a single argument of type UpdateAzureKeyVaultKmsInput.
- Returns System.String.
### updatercvchildcnplocation
Changes the redundancy or storage tier of one child location of a Rubrik
Cloud Vault Azure cloud-native archival group. Values not given are kept.
Moving from the Backup tier to the Archive tier can require a Quorum
Authorization policy.

- There is a single argument of type UpdateRcvAzureChildCnpLocationInput.
- Returns Target.
### updatereaderlocationmasterkeywithkeyvaultkey
Updates a reader archival location's master key to an Azure Key Vault key.

- There is a single argument of type UpdateReaderLocationMasterKeyWithAzureKeyVaultKeyInput.
- Returns System.String.
### updatetarget
Updates an Azure archival target on the Rubrik cluster.

- There is a single argument of type UpdateAzureTargetInput.
- Returns Target.
### updatetenantforsubscription
Updates the Tenant of the Azure Subscription added in RSC.

- There is a single argument of type AzureUpdateTenantForSubscriptionInput.
- Returns System.String.
### upgradecloudaccount
Update permissions of the Azure Subscriptions cloud account for given feature.

- There is a single argument of type UpgradeAzureCloudAccountInput.
- Returns UpgradeAzureCloudAccountReply.
### upgradecloudaccountpermissionswithoutoauth
Set Azure Cloud Account feature status to Connected from Update Permissions state without any permission validation. It should be used by caution from cloud accounts which have been set up without using OAuth, only after adding the latest permissions that are required.

- There is a single argument of type UpgradeAzureCloudAccountPermissionsWithoutOauthInput.
- Returns UpgradeAzureCloudAccountPermissionsWithoutOauthReply.
### upgradedevopscloudaccount
Upgrades permissions for an Azure DevOps cloud account to support
additional features or permission groups.

- There is a single argument of type UpgradeAzureDevOpsCloudAccountInput.
- Returns UpgradeAzureDevOpsCloudAccountReply.
### upgradedevopscloudaccountwithoutoauth
Upgrades an Azure DevOps cloud account that was onboarded without
OAuth, enabling additional features or permission groups. Before
calling this mutation, generate a new script with
generateAzureDevOpsOnboardingScript for the complete desired feature set
and run it against the organization to grant the new permissions.

- There is a single argument of type UpgradeAzureDevOpsCloudAccountWithoutOauthInput.
- Returns UpgradeAzureDevOpsCloudAccountWithoutOauthReply.
