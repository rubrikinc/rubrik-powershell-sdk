# New-RscQueryAzure
## Subcommands
### addirectories
Lists all Azure AD directories for the account.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortBy - HierarchySortByField: Sort hierarchy objects according to the hierarchy field.
    - sortOrder - SortOrder: Sorts the order of results.
    - filter - list of Filters: Hierarchy object filter.
- Returns AzureAdDirectoryConnection.
### addirectory
Details of the Azure AD corresponding to the workload ID.

- There is a single argument of type System.String.
- Returns AzureAdDirectory.
### adobjectsbytype
Details of the Azure AD objects corresponding to the type.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - input - AzureAdObjectTypeInput: Input for the azureAdObjectsByType API.
    - sortByOption - list of AzureAdObjectSearchTypes: Ordered list sorted by column names.
    - sortOrder - SortOrder: Sorts the order of results.
- Returns AzureAdObjectConnection.
### armtemplatesbyfeature
Retrieve ARM templates for role definition and role assignment.

- There is a single argument of type AzureArmTemplatesByFeatureInput.
- Returns list of AzureArmTemplateByFeatures.
### azureregions
Get all available regions for Azure.

- There is a single argument of type System.String.
- Returns list of AzureCloudAccountRegions.
### azurestorageaccounts
List all Azure storage accounts by resource group.

- There is a single argument of type AzureStorageAccountsReq.
- Returns list of System.Strings.
### azurevnets
Get VNets for a given account in Azure.

- There is a single argument of type AzureVnetReq.
- Returns list of System.Strings.
### blobcontainersbystorageaccount
List all Azure blob containers by storage account.

- There are 5 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - input - AzureBlobContainersByStorageAccountInput: Azure blob containers request parameters by storage account.
- Returns AzureBlobContainerCcprovisionConnection.
### cdmversions
Get all Rubrik CDM versions in the Azure marketplace.

- There is a single argument of type AzureCdmVersionReq.
- Returns list of AzureCdmVersions.
### checkpersistentstoragesubscriptioncanunmap
Checks if we can unmap the archival location from the subscription.

- There are 3 arguments.
    - cloudAccountId - System.String: The Rubrik ID of the cloud account.
    - feature - CloudAccountFeature: A cloud account feature of Rubrik Security Cloud.
    - unmappingValidationType - UnmappingValidationType: Unmapping validation type.
- Returns CheckAzurePersistentStorageSubscriptionCanUnmapReply.
### cloudaccountdetailsforfeature
Returns the Azure cloud account linked to a Rubrik Azure feature ID: the subscription ID, tenant domain, Azure cloud type, and permission groups. SAP HANA systems on Azure carry this ID as azureFeatureId.

- There is a single argument of type System.String.
- Returns AzureCloudAccountDetailsForFeatureReply.
### cloudaccountmissingpermissions
Retrieves a list of all the missing permissions on Azure subscriptions that are a part of the Azure Cloud Account.

- There are 3 arguments.
    - sessionId - System.String: Session ID of the current OAuth session.
    - subscriptionIds - list of System.Strings: List of Azure subscription IDs.
    - cloudAccountAction - CloudAccountAction: The cloud account action to be performed. Some examples are: isCreate, isUpdateRegions, isDelete.
- Returns list of AzureSubscriptionMissingPermissionss.
### cloudaccountpermissionconfig
Retrieves the configuration consisting of role permissions and feature policy version required for Azure subscription setup. Features refer to the Polaris features that the customer wants to be enabled on the cloud account.

- There are 2 arguments.
    - feature - CloudAccountFeature: A cloud account feature of Rubrik Security Cloud.
    - permissionsGroups - list of PermissionsGroups: Cloud account feature permissions groups.
- Returns AzureCloudAccountPermissionConfigResponse.
### cloudaccountsubnetsbyregion
Retrieves all subnets in the specified region and subscription. Subnets allow you to choose IP address range of your choice. For more information, see https://docs.microsoft.com/en-us/azure/virtual-network/network-overview#virtual-network-and-subnets.

- There are 2 arguments.
    - cloudAccountId - System.String: The Rubrik ID of the cloud account.
    - region - AzureCloudAccountRegion: Azure region.
- Returns list of AzureNativeSubnets.
### cloudaccountsubscriptionsbyfeature
Retrieves a list of all Azure Subscriptions with feature details such as feature, status, and regions.

- There are 3 arguments.
    - feature - CloudAccountFeature: A cloud account feature of Rubrik Security Cloud.
    - subscriptionStatusFilters - list of CloudAccountStatuss: List of subscription status filters to apply.
    - permissionsGroupFilters - list of FeatureWithPermissionsGroupss: List of feature-to-permission group filters to apply.
- Returns list of AzureSubscriptionWithFeaturesTypes.
### cloudaccountsubscriptionwithfeatures
Retrieves the details of the Azure cloud account.

- There is a single argument of type System.String.
- Returns AzureCloudAccountSubscriptionWithFeatures.
### cloudaccounttenant
Retrieves the details of the Azure tenant and all the subscriptions of the tenant, for a feature.

- There are 6 arguments.
    - tenantId - System.String: Tenant ID of the Azure tenant.
    - feature - CloudAccountFeature: A cloud account feature of Rubrik Security Cloud.
    - features - list of CloudAccountFeatures: Cloud account features. Rubrik offers a cloud account feature as part of Rubrik Security Cloud (RSC).
    - subscriptionStatusFilters - list of CloudAccountStatuss: List of subscription status filters to apply.
    - subscriptionSearchText - System.String: Search text for subscription name and native ID.
    - subscriptionIdsFilter - list of System.Strings: List of subscription IDs to filter on.
- Returns AzureCloudAccountTenant.
### cloudaccounttenants
Retrieves a list of all the Azure tenants and tenant subscriptions for features. The list can be filtered by feature status, subscription native ID, subscription name, and tenant domain names.

- There are 7 arguments.
    - features - list of CloudAccountFeatures: Cloud account features. Rubrik offers a cloud account feature as part of Rubrik Security Cloud (RSC).
    - feature - CloudAccountFeature: A cloud account feature of Rubrik Security Cloud.
    - includeSubscriptionDetails - System.Boolean: Specifies whether the details about the subscriptions in the tenants are included in the response or not.
    - azureTenants - list of System.Strings: List of Azure tenants domain names.
    - status - list of CloudAccountStatuss: List of cloud account status filters.
    - aggregateByTenant - System.Boolean: When true, returns one tenant per actual tenant (deduplicated by tenant_id). When false or not set (default), returns one tenant per (tenant, feature) pair (legacy behavior). Use this when you need accurate subscription counts and don't want duplicate tenants.
    - managementGroupCustomerIds - list of System.Strings: Filter subscriptions by management group customer IDs. When provided, only subscriptions belonging to these management groups are returned. Empty or not set means no filter (all subscriptions included).
- Returns list of AzureCloudAccountTenants.
### cloudaccounttenantwithexoconfigs
Retrieves details about the Azure cloud account tenant including the Exocompute configurations for the tenant subscriptions, for a specified feature.

- There are 6 arguments.
    - tenantId - System.String: Tenant ID of the Azure tenant.
    - feature - CloudAccountFeature: A cloud account feature of Rubrik Security Cloud.
    - features - list of CloudAccountFeatures: Cloud account features. Rubrik offers a cloud account feature as part of Rubrik Security Cloud (RSC).
    - subscriptionStatusFilters - list of CloudAccountStatuss: List of subscription status filters to apply.
    - subscriptionSearchText - System.String: Search text for subscription name and native ID.
    - subscriptionIdsFilter - list of System.Strings: List of subscription IDs to filter on.
- Returns AzureCloudAccountTenantWithExoConfigs.
### clusterstorageaccountredundancy
Retrieves the current redundancy and conversion status for the Azure
storage account associated with the specified cloud cluster.

- There is a single argument of type AzureClusterStorageAccountRedundancyInput.
- Returns AzureClusterStorageAccountRedundancyReply.
### compareadobjectattributes
Compares the live Entra ID and snapshot attributes of an Azure AD object.

- There is a single argument of type CompareAzureAdObjectAttributesInput.
- Returns CompareObjectAttributesResponse.
### devopscheckifauthenticationmechanismvalidfororg
Returns which authentication mechanisms, OAuth or non-OAuth, can be
used to add a new Azure DevOps organization under the given Azure AD
tenant. All Azure DevOps organizations in a tenant must use the same
mechanism: after the first organization is added, only that mechanism
remains valid. Both mechanisms are valid when the tenant has no Azure
DevOps organizations. Call this before choosing an onboarding flow.

- There are 2 arguments.
    - tenantId - System.String: Azure AD (Entra ID) tenant identifier whose existing onboarding (if any) is being probed.
    - cloudType - AzureCloudType: Azure cloud environment the tenant belongs to. Required because stored app credentials are partitioned by cloud type.
- Returns AzureDevOpsCheckIfAuthenticationMechanismValidForOrgReply.
### devopsconnectionstatussummary
Returns the connection status of every Azure DevOps cloud account in an
organization.

- The devopsconnectionstatussummary subcommand takes no arguments.
- Returns AzureDevOpsConnectionStatusSummaryReply.
### devopsdevcollabsnapshotsbyrepository
QueryAzureDevOpsDevCollabSnapshotsByRepository lists developer-collaboration
snapshots for the given Azure DevOps repository. Callers must supply both the
repository and the ID of the project that owns it.

- There are 9 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - repositoryId - System.String: Managed object UUID of the Azure DevOps repository.
    - projectId - System.String: Managed object UUID of the Azure DevOps project that owns
the repository.
    - timeRange - DevOpsTimeRangeFilter: Time range filter for the snapshots. Either start_time or
end_time may be omitted; omitting start_time returns all snapshots up to
end_time, omitting end_time returns all snapshots from start_time onward.
    - sortOrder - HierarchySortOrder: Sort order for the snapshots.
    - paginationParam - Pagination: Pagination parameters for the query.
- Returns DevOpsSnapshotConnection.
### devopsorganization
Query Azure DevOps organization object.

- There is a single argument of type System.String.
- Returns AzureDevOpsOrganization.
### devopsorganizations
Query Azure DevOps organization objects.

- There are 10 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - queryType - QueryType: The type of query to perform (CHILDREN or DESCENDANTS).
    - ancestorId - System.String: Ancestor object/root ID.
    - filter - list of Filters: The hierarchy object filter.
    - sortBy - HierarchySortByField: Sort hierarchy objects according to the hierarchy field.
    - sortOrder - SortOrder: Sorts the order of results.
    - workloadHierarchy - WorkloadLevelHierarchy: Each enumeration value represents the hierarchy of a specific workload type for RBAC and SLA Domain assignments.  A value of 'None' represents the hierarchy of all workload types.
- Returns AzureDevOpsOrganizationConnection.
### devopsorgsintenant
Lists all Azure DevOps organizations in the tenant that the OAuth user
has access to. Must be called after completeAzureDevOpsOauth in the same
OAuth session.

- There is a single argument of type System.String.
- Returns list of AzureDevOpsOrgInfos.
### devopsproject
Query Azure DevOps project object.

- There is a single argument of type System.String.
- Returns AzureDevOpsProject.
### devopsprojects
Query Azure DevOps project objects.

- There are 10 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - queryType - QueryType: The type of query to perform (CHILDREN or DESCENDANTS).
    - ancestorId - System.String: Ancestor object/root ID.
    - filter - list of Filters: The hierarchy object filter.
    - sortBy - HierarchySortByField: Sort hierarchy objects according to the hierarchy field.
    - sortOrder - SortOrder: Sorts the order of results.
    - workloadHierarchy - WorkloadLevelHierarchy: Each enumeration value represents the hierarchy of a specific workload type for RBAC and SLA Domain assignments.  A value of 'None' represents the hierarchy of all workload types.
- Returns AzureDevOpsProjectConnection.
### devopsrepositories
Query Azure DevOps repository objects.

- There are 10 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - queryType - QueryType: The type of query to perform (CHILDREN or DESCENDANTS).
    - ancestorId - System.String: Ancestor object/root ID.
    - filter - list of Filters: The hierarchy object filter.
    - sortBy - HierarchySortByField: Sort hierarchy objects according to the hierarchy field.
    - sortOrder - SortOrder: Sorts the order of results.
    - workloadHierarchy - WorkloadLevelHierarchy: Each enumeration value represents the hierarchy of a specific workload type for RBAC and SLA Domain assignments.  A value of 'None' represents the hierarchy of all workload types.
- Returns AzureDevOpsRepositoryConnection.
### devopsrepository
Query Azure DevOps repository object.

- There is a single argument of type System.String.
- Returns AzureDevOpsRepository.
### diskencryptionsetsbyregion
List of all Azure Disk Encryption Sets in a region using Rubrik subscription ID.

- There are 2 arguments.
    - azureSubscriptionRubrikId - System.String: Rubrik ID of the Azure Subscription.
    - region - AzureNativeRegion: The azure region.
- Returns list of AzureNativeDiskEncryptionSets.
### diskencryptionsetsbyregionfromnativeid
List of all Azure Disk Encryption Sets in a region using Azure's native subscription ID. Use this for exocompute-only subscriptions that don't have a Rubrik subscription ID.

- There are 2 arguments.
    - azureSubscriptionNativeId - System.String: Azure's native subscription ID.
    - region - AzureNativeRegion: The azure region.
- Returns list of AzureNativeDiskEncryptionSets.
### doesdevopsrefreshtokenexist
Checks whether RSC has an Azure DevOps OAuth refresh token stored for the
current user and the specified Microsoft Entra ID tenant. Returns true when
the token exists, so Azure DevOps operations such as recovery can run
without asking the user to authenticate again.

- There is a single argument of type System.String.
- Returns System.Boolean.
### encryptionkeys
Lists the encryption keys in an Azure Key Vault.

- There is a single argument of type AzureEncryptionKeysInput.
- Returns list of AzureEncryptionKeys.
### exocomputeconfigsinaccount
Retrieves a list of Azure Exocompute configurations filtered by a cloud account ID or a search query.

- There are 2 arguments.
    - azureExocomputeSearchQuery - System.String: A query that searches for Exocompute configurations with an account name or account native ID that is prefixed by the search query.
    - cloudAccountIDs - list of System.Strings: IDs of cloud accounts.
- Returns list of AzureExocomputeConfigsInAccounts.
### exocomputenetworksetuptemplate
Returns the Azure Resource Manager templates that create the virtual
network, subnet, and network security group Exocompute needs in each
requested region.

- There is a single argument of type GetAzureExocomputeNetworkSetupTemplateReq.
- Returns GetAzureExocomputeNetworkSetupTemplateReply.
### generatedevopsonboardingscript
Generates bash and PowerShell onboarding scripts for adding Azure
DevOps organizations without OAuth. Run either script to create
Rubrik's permission groups in each Azure DevOps organization, and to add
the Service Principal of the app whose credentials you stored with
azureSetRubrikCustomerAppForAzureDevops to those groups with a Basic
access level. The scripts authenticate with your Azure CLI session
(`az login`), so no Personal Access Token is needed. Run the script
before calling addAzureDevOpsCloudAccountWithoutOauth or
upgradeAzureDevOpsCloudAccountWithoutOauth.

- There is a single argument of type GenerateAzureDevOpsOnboardingScriptReq.
- Returns GenerateAzureDevOpsOnboardingScriptReply.
### hasrelicadsnapshot
Checks if Microsoft Entra ID has relic snapshots.

- There is a single argument of type HasRelicAzureAdSnapshotInput.
- Returns HasRelicAzureAdSnapshotReplyType.
### hostedazureregions
ListSupportedAzureRegionsV2 returns the Azure regions supported by
Rubrik-Hosted SaaS protection for the caller's account.

- The hostedazureregions subcommand takes no arguments.
- Returns AzureRegionsResp.
### isstorageaccountnameavailable
Specifies whether the given storage account name is valid and available in Azure to be assigned to a new storage account. When the value is true, the specified account name is available in Azure.

- There are 2 arguments.
    - azureSubscriptionRubrikId - System.String: Rubrik ID of the Azure Subscription.
    - storageAccountName - System.String: A unique name for the storage account. Storage account names must be between 3 and 24 characters in length and may contain numbers and lowercase letters only.
- Returns System.Boolean.
### keynamesinkeyvault
Lists the key names in the given Azure Key Vault connection. Use
keyVersionsForKeyNameInAzureKeyVault for the versions of one key.

- There is a single argument of type System.String.
- Returns list of System.Strings.
### keyvaultsbyregion
List of all Azure Key Vaults in a region.

- There is a single argument of type AzureKeyVaultsInput.
- Returns list of AzureKeyVaults.
### keyversionsforkeynameinkeyvault
Get information for a specific key in the Azure Key Vault.

- There is a single argument of type GetKeyVersionsOfAzureKeyInput.
- Returns list of KeyVersionInAzureKeyVaults.
### listmanagementgrouphierarchy
Lists, as a flat list, the management groups under a given Azure
management group; only direct children unless shouldRecurse is true.

- There is a single argument of type AzureListManagementGroupHierarchyReq.
- Returns AzureListManagementGroupHierarchyReply.
### listmanagementgroups
Lists the Azure management groups the user can read.

- There is a single argument of type AzureListManagementGroupsReq.
- Returns AzureListManagementGroupsReply.
### localexporttargetclusters
List Azure Local clusters eligible as export destinations for a snapshot.

- There is a single argument of type System.String.
- Returns AzureLocalExportTargetClustersResponse.
### locallogicalnetworks
List logical networks attached to the destination cluster.

- There is a single argument of type System.String.
- Returns AzureLocalLogicalNetworksResponse.
### localresourcegroups
List resource groups in the destination subscription.

- There is a single argument of type System.String.
- Returns AzureLocalResourceGroupsResponse.
### managedidentities
List all managed identities for Azure resources.

- There is a single argument of type AzureManagedIdentitiesRequest.
- Returns list of AzureManagedIdentitys.
### marketplacetermsinfo
Check Azure marketplace terms acceptance status for a given CDM version.

- There is a single argument of type CheckAzureMarketplaceTermsReq.
- Returns CheckAzureMarketplaceTermsReply.
### nsgs
Get all available network security groups for Azure.

- There is a single argument of type AzureNsgRequest.
- Returns list of System.Strings.
### postgresflexibleserver
Retrieves an Azure Postgres Flexible Server. For more information, see https://learn.microsoft.com/en-us/azure/postgresql/flexible-server/overview.

- There is a single argument of type System.String.
- Returns AzurePostgresFlexibleServer.
### postgresflexibleservers
Retrieves a paginated list of all Azure Postgres Flexible Servers.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortBy - AzurePostgresFlexibleServerSortFields: Sort fields for list of Azure Postgres Flexible Servers.
    - sortOrder - SortOrder: Sorts the order of results.
    - azurePostgresFlexibleServerFilters - AzurePostgresFlexibleServerFilters: Filters for listing Azure Postgres Flexible Servers.
- Returns AzurePostgresFlexibleServerConnection.
### rcvblimigrationdetails
Lists Rubrik Cloud Vault Azure locations that do not yet use blob-level
immutability, with each location's migration status, Rubrik cluster,
storage usage, and any reason migration is unavailable.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - BliMigrationDetailsFilter - RcvBliMigrationFilter: Filters locations by migration status and other fields.
    - sortBy - RcvBliMigrationDetailsSortByField: Field to sort the results by.
    - sortOrder - SortOrder: Sort order (ascending or descending).
- Returns RcvBliMigrationDetailsConnection.
### regions
Gets the Azure regions for the given subscription.

- There are 6 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - tenantId - System.String: Azure tenant ID.
    - subscriptionId - System.String: Azure subscription ID.
- Returns RegionConnection.
### regionswithazdetails
Retrieve all available regions for Azure with availability zone details.

- There is a single argument of type System.String.
- Returns list of AzureLocationDetailTypes.
### resourcegroups
Gets the Azure resource groups for the given subscription.

- There are 6 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - tenantId - System.String: Azure tenant ID.
    - subscriptionId - System.String: Azure subscription ID.
- Returns ResourceGroupConnection.
### resourcegroupsfromazure
Retrieves a list of all resource groups in the specified account.

- There are 3 arguments.
    - cloudAccountId - System.String: The Rubrik ID of the cloud account.
    - azureSubscriptionNativeId - System.String: The Native ID of the subscription.
    - feature - CloudAccountFeature: A cloud account feature of Rubrik Security Cloud.
- Returns list of AzureResourceGroups.
### searchadsnapshot
Search for azureAdObjects in a snapshot.

- There are 5 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - input - SearchAzureAdSnapshotInput: Input for searching for Azure AD objects in a snapshot.
- Returns AzureAdObjectConnection.
### sqldatabase
Retrieves an Azure SQL Database. Refers to the fully managed SQL database built for the cloud. For more information, see https://azure.microsoft.com/en-us/products/azure-sql/database/.

- There are 2 arguments.
    - azureSqlDatabaseRubrikId - System.String: Rubrik ID of the Azure SQL Database.
    - includeSecurityMetadata - System.Boolean: Filter to include the security metadata.
- Returns AzureSqlDatabaseDb.
### sqldatabasedbpointintimerestorewindowfromazure
Point-in-Time (PiT) restore window of the Azure SQL Database instance in the Azure native account. Refers to the range of time within which the database is available to be restored to a particular point in time. For more information, see https://azure.microsoft.com/en-in/blog/azure-sql-database-point-in-time-restore/.

- There are 4 arguments.
    - subscriptionId - System.String: Subscription ID.
    - resourceGroupName - System.String: Resource Group Name.
    - azureSqlDatabaseServerName - System.String: Name of the Azure SQL Database server.
    - azureSqlDatabaseName - System.String: Name of the Azure SQL Database.
- Returns AzureNativeSqlDatabasePointInTimeRestoreWindow.
### sqldatabases
Retrieves a paginated list of all Azure SQL Databases.

- There are 8 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortBy - AzureSqlDatabaseSortFields: Sort fields for list of Azure SQL Databases.
    - sortOrder - SortOrder: Sorts the order of results.
    - azureSqlDatabaseFilters - AzureSqlDatabaseFilters: Filters for listing Azure SQL Databases.
    - includeSecurityMetadata - System.Boolean: Filter to include the security metadata.
- Returns AzureSqlDatabaseDbConnection.
### sqldatabaseserver
Retrieves an Azure SQL Database Server. Refers to the server that contains the Azure SQL Databases. For more information, see https://docs.microsoft.com/en-us/azure/azure-sql/database/logical-servers.

- There is a single argument of type System.String.
- Returns AzureSqlDatabaseServer.
### sqldatabaseserverelasticpools
Retrieves the list of elastic pools available for a SQL Database Server.For more information, see https://docs.microsoft.com/en-us/azure/azure-sql/database/elastic-pool-overview.

- There are 4 arguments.
    - subscriptionId - System.String: Subscription ID.
    - resourceGroupName - System.String: Resource Group Name.
    - azureSqlDatabaseServerName - System.String: Name of the Azure SQL Database server.
    - azureSqlDatabaseServerRubrikId - System.String: Rubrik ID of the Azure SQL Database Server.
- Returns list of AzureSqlDatabaseServerElasticPools.
### sqldatabaseservers
Retrieves a paginated list of all Azure SQL Database Servers.

- There are 8 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortBy - AzureSqlDatabaseServerSortFields: Sort fields for list of Azure SQL Database Servers.
    - sortOrder - SortOrder: Sorts the order of results.
    - azureSqlDatabaseServerFilters - AzureSqlDatabaseServerFilters: Filters for listing Azure SQL Database Servers.
    - authorizedOperationFilter - Operation: Filters the results to objects on which the caller is authorized to perform the specified operation. Only privilege operations are accepted.
- Returns AzureSqlDatabaseServerConnection.
### sqlmanagedinstancedatabase
Retrieves an Azure SQL Managed Instance Database. Refers to the database engine compatible with the latest SQL Server (Enterprise Edition) database engine. For more information, see https://docs.microsoft.com/en-us/azure/azure-sql/managed-instance/sql-managed-instance-paas-overview.

- There are 2 arguments.
    - azureSqlManagedInstanceDatabaseRubrikId - System.String: Rubrik ID of the Azure SQL Managed Instance Database.
    - includeSecurityMetadata - System.Boolean: Filter to include the security metadata.
- Returns AzureSqlManagedInstanceDatabase.
### sqlmanagedinstancedatabases
Retrieves a paginated list of all Azure SQL Managed Instance Databases.

- There are 8 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortBy - AzureSqlManagedInstanceDatabaseSortFields: Sort fields for list of Azure SQL Managed Instance Databases.
    - sortOrder - SortOrder: Sorts the order of results.
    - azureSqlManagedInstanceDatabaseFilters - AzureSqlManagedInstanceDatabaseFilters: Filters for listing Azure SQL Managed Instance Databases.
    - includeSecurityMetadata - System.Boolean: Filter to include the security metadata.
- Returns AzureSqlManagedInstanceDatabaseConnection.
### sqlmanagedinstancedbpointintimerestorewindowfromazure
Point-in-Time (PiT) restore window of the Azure SQL Managed Instance database in the Azure native account. Refers to the range of time within which the database is available to be restored to a particular point in time. For more information, see https://docs.microsoft.com/en-us/azure/azure-sql/managed-instance/point-in-time-restore?tabs=azure-portal.

- There are 4 arguments.
    - subscriptionId - System.String: Subscription ID.
    - resourceGroupName - System.String: Resource Group Name.
    - azureSqlManagedInstanceName - System.String: Name of the Azure SQL Managed Instance.
    - azureSqlDatabaseName - System.String: Name of the Azure SQL Database.
- Returns AzureNativeSqlDatabasePointInTimeRestoreWindow.
### sqlmanagedinstanceserver
Retrieves an Azure SQL Managed Instance Server. Refers to the server the Azure SQL Managed Instance Database is a part of.

- There is a single argument of type System.String.
- Returns AzureSqlManagedInstanceServer.
### sqlmanagedinstanceservers
Retrieves a paginated list of all Azure SQL Managed Instance Servers.

- There are 8 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortBy - AzureSqlManagedInstanceServerSortFields: Sort fields for list of Azure SQL Managed Instance Servers.
    - sortOrder - SortOrder: Sorts the order of results.
    - azureSqlManagedInstanceServerFilters - AzureSqlManagedInstanceServerFilters: Filters for listing Azure SQL Managed Instance Servers.
    - authorizedOperationFilter - Operation: Filters the results to objects on which the caller is authorized to perform the specified operation. Only privilege operations are accepted.
- Returns AzureSqlManagedInstanceServerConnection.
### storageaccountcontainers
Retrieves the list of containers for the specified storage account.

- There are 8 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortBy - StorageAccountContainersSortByField: Sorts the containers by field.
    - sortOrder - SortOrder: Sorts the order of results.
    - filter - list of StorageAccountContainersFilterInputs: Filters the containers by field.
    - azureStorageAccountRubrikId - System.String: Rubrik ID for the Azure Storage Account.
- Returns BlobContainerConnection.
### storageaccountexcludedcontainers
Retrieves the list of containers excluded from protection for the specified storage account.

- There are 8 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortBy - ExcludedContainersSortByField: Sorts the excluded containers by field.
    - sortOrder - SortOrder: Sorts the order of results.
    - filter - list of StorageAccountContainersFilterInputs: Filters the containers by field.
    - azureStorageAccountRubrikId - System.String: Rubrik ID for the Azure Storage Account.
- Returns ExcludedContainerConnection.
### storageaccounts
Gets the storage accounts for the given subscription.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - tenantId - System.String: Azure tenant ID.
    - subscriptionId - System.String: Azure subscription ID.
    - regionName - System.String: Azure region name.
- Returns StorageAccountConnection.
### storageaccountsbyregion
List all Azure storage accounts by region.

- There is a single argument of type AzureStorageAccountsByRegionInput.
- Returns list of AzureStorageAccountCcprovisions.
### subnets
Gets the subnets for the given VNet.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - tenantId - System.String: Azure tenant ID.
    - subscriptionId - System.String: Azure subscription ID.
    - vNetId - System.String: Azure VNet ID.
- Returns SubnetConnection.
### subscriptions
Gets the subscriptions for the given Azure tenant.

- There are 5 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - tenantId - System.String: Azure tenant ID.
- Returns AzureSubscriptionConnection.
### subscriptionwithexocomputemappings
Retrieves a list of all Azure subscriptions with Exocompute subscription mapping.

- There are 2 arguments.
    - features - list of CloudAccountFeatures: Cloud account features. Rubrik offers a cloud account feature as part of Rubrik Security Cloud (RSC).
    - exocomputeSubscriptionIdsFilter - list of System.Strings: List of mapped Exocompute subscription IDs.
- Returns list of AzureSubscriptionWithExocomputeMappings.
### supportedadregions
Lists all the supported Azure AD regions.

- The supportedadregions subcommand takes no arguments.
- Returns SupportedAzureAdRegions.
### validatebackuplocationusablefordevops
Validates that the backup location is available and suitable for Azure
DevOps protection.

- There is a single argument of type ValidateBackupLocationUsableForAzureDevOpsReq.
- Returns System.String.
### validatecloudaccountexocomputeconfigurations
Validates if Azure subnets are correctly configured for running Azure Kubernetes Service (AKS) Clusters. When correctly configured, the Azure subnets allow the required region-specific outbound connectivity and do not overlap with Azure restricted IP Address Space.

- There is a single argument of type ValidateAzureCloudAccountExocomputeConfigurationsInput.
- Returns ValidateAzureSubnetsForCloudAccountExocomputeReply.
### validatecreateclusterinput
Validates Azure cluster create request.

- There is a single argument of type CreateAzureClusterInput.
- Returns ValidationReply.
### validatedevopsprojectname
Checks whether a name can be used for a new project in an Azure DevOps
organization, for example before recovering a project to a new name.
The name must follow Azure DevOps project naming rules and must not
match an existing project in the organization. An unusable name is
reported in the reply with the reason, not as an error.

- There are 2 arguments.
    - orgId - System.String: RSC ID of the Azure DevOps organization.
    - projectName - System.String: Project name to check.
- Returns ValidateAzureDevOpsProjectNameReply.
### validatedevopsrepositoryname
ValidateAzureDevOpsRepositoryName validates the name of the repository.

- There are 3 arguments.
    - orgId - System.String: The ID of the organization.
    - projectId - System.String: The ID of the project.
    - repositoryName - System.String: The name of the repository to validate.
- Returns ValidateAzureDevOpsRepositoryNameReply.
### vnets
Gets the VNets for the given subscription.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - tenantId - System.String: Azure tenant ID.
    - subscriptionId - System.String: Azure subscription ID.
    - regionName - System.String: Azure region name.
- Returns VnetConnection.
