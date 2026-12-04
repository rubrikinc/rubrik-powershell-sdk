# New-RscQueryCloudAccount
## Subcommands
### accounts
List of cloud accounts.

- The accounts subcommand takes no arguments.
- Returns list of CloudAccountInfos.
### cloudaccount
Get cloud account details for a given cloud account ID.

- There is a single argument of type System.String.
- Returns CloudAccount.
### cloudaccounts
List all cloud accounts.

- There are 4 arguments.
    - sortBy - CloudAccountSortByFieldEnum: Specification on how to sort a list of cloud accounts.
    - sortOrder - SortOrder: Sorts the order of results.
    - filter - list of CloudAccountFilterInputs: Specification on how to filter a list of cloud accounts.
    - features - list of CloudAccountFeatures: Filters and shows cloud accounts for a specific use-cases or features. Default value: [ARCHIVAL].
- Returns list of CloudAccounts.
### currentfeaturepermissions
Current permissions are granted by the client to Rubrik. For Azure, permissions are retrieved for specified features and groups. If none are specified, all active features are included. For AWS and GCP, permissions for all active features are returned. Outdated permissions will trigger an Update Permissions state.

- There are 4 arguments.
    - cloudVendor - CloudVendor: Vendor of the cloud account.
    - cloudAccountIds - list of System.Strings: List of Rubrik IDs of the cloud accounts.
    - permissionsGroupFilters - list of FeatureWithPermissionsGroupss: List of feature-to-permission group filters to apply.
    - awsIamPairId - System.String: Internal ID of the IAM pair. When provided, DCRB feature permissions for this IAM pair will also be included. Only applicable for AWS cloud vendor.
- Returns list of CloudAccountFeaturePermissions.
### devopslistcurrentpermissions
Retrieves currently configured permissions for a DevOps cloud account
organization.

- There is a single argument of type DevOpsCloudAccountListCurrentPermissionsReq.
- Returns DevOpsCloudAccountListCurrentPermissionsReply.
### devopslistlatestpermissions
Retrieves the most recent permission definitions available for DevOps
features and permission groups.

- There is a single argument of type DevOpsCloudAccountListLatestPermissionsReq.
- Returns DevOpsCloudAccountListLatestPermissionsReply.
### exocomputemappings
List the mappings from accounts to Exocompute cloud accounts with specified filters.

- There are 2 arguments.
    - cloudVendor - CloudVendor: Vendor of the cloud account.
    - exocomputeAccountIdsFilter - list of System.Strings: List of mapped Exocompute account IDs.
- Returns list of CloudAccountsExocomputeAccountMappings.
### forcedeleteeligibility
Checks whether a cloud account can be force-deleted, and returns the
reason when it cannot. Use before forceDeleteCloudAccount.

- There is a single argument of type ForceDeleteCloudAccountEligibilityInput.
- Returns ForceDeleteCloudAccountEligibilityReply.
### getlistfilters
Returns the values available to filter cloud account lists by, such as
tenant domain names and management group IDs.

- There is a single argument of type CloudAccountsGetListFiltersReq.
- Returns CloudAccountsGetListFiltersReply.
### getmissingpermissions
Retrieves a list of all the missing permissions for the specified cloud account IDs.

- There is a single argument of type GetMissingPermissionsInput.
- Returns GetMissingPermissionsReply.
### iampairsbyandlocation
Lists the IAM pairs of an AWS role-based cloud account. If an AWS S3 archival location is given, also lists the permission groups each pair is missing for it.

- There is a single argument of type AllIamPairsByCloudAccountAndLocationInput.
- Returns list of AwsIamPairsWithMissingPermissions.
### latestfeaturepermissions
Latest Permissions are the most recent set of permissions we require for a feature. This will retrieve the permissions for all the features currently active in the accounts along with the features passed in the call.

- There are 4 arguments.
    - cloudVendor - CloudVendor: Vendor of the cloud account.
    - cloudAccountIds - list of System.Strings: List of Rubrik IDs of the cloud accounts.
    - features - list of CloudAccountFeatures: Cloud account features.
    - featuresWithPermissionsGroups - list of FeatureWithPermissionsGroupss: Cloud account features with specific permissions groups.
- Returns list of CloudAccountFeaturePermissions.
### listcertificateusages
Lists certificate usage for a specified cloud account and type.

- There is a single argument of type ListCertificateUsagesForCloudAccountInput.
- Returns ListCertificateUsagesForCloudAccountResp.
### withexocomputemappings
Retrieves the list of all accounts with their Exocompute account mapping, if exists.

- There are 3 arguments.
    - cloudVendor - CloudVendor: Vendor of the cloud account.
    - features - list of CloudAccountFeatures: Cloud account features. Rubrik offers a cloud account feature as part of Rubrik Security Cloud (RSC).
    - exocomputeAccountIdsFilter - list of System.Strings: List of mapped Exocompute account IDs.
- Returns list of CloudAccountWithExocomputeMappings.
