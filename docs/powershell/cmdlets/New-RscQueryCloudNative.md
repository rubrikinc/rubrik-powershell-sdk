# New-RscQueryCloudNative
## Subcommands
### accountsforcloudtype
Retrieves all the cloud accounts for the given cloud provider type.

- There is a single argument of type CloudVendor.
- Returns list of CloudNativeAccounts.
### application
GetCloudNativeApplication gets a cloud native application by ID.

- There are 2 arguments.
    - id - System.String: Application ID.
    - shouldIncludeTargetAccountAdditionalInfo - System.Boolean: When true, enriches the
response with target cloud account name and status.
- Returns CloudNativeApplication.
### applications
ListCloudNativeApplications lists cloud native applications based on
filters and sorting.

- There are 6 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - filter - ListApplicationsFilter: Filter cloud applications.
    - sortBy - ListCloudNativeApplicationsSortParam: Sort cloud applications.
- Returns CloudNativeApplicationConnection.
### applicationsnapshots
Returns a cloud native application's config snapshot and the snapshots of
every workload in it.

- There are 5 arguments.
    - applicationId - System.String: Application managed object ID.
    - timeFilter - SnapshotTimeFilter: Time range filter.
    - qualityFilter - SnapshotQualityFilter: Quality and status filters.
    - getFullDetails - System.Boolean: Whether to include full details.
    - preferredLocationType - CloudNativeSnapshotLocationType: Preferred snapshot location.
- Returns GetCloudNativeApplicationSnapshotsReply.
### applicationworkloadsbyconfigsnapshot
GetCloudNativeApplicationWorkloadsByConfigSnapshot
returns the list of workload IDs grouped by cloud
native object type for a given application and config
snapshot. Used during application recovery to identify
the underlying cloud native workloads.

- There are 2 arguments.
    - applicationId - System.String: Application managed object ID.
    - snapshotId - System.String: Snapshot ID to look up workloads.
- Returns GetCloudNativeApplicationWorkloadsByConfigSnapshotReply.
### checkarchivedsnapshotslocked
Archived snapshot locking related details for a workload. If no snapshot IDs are passed, all the globally unexpired source snapshots are checked.
A source snapshot that has no archival copy is reported as invalid rather than as locked or unlocked.

- There are 2 arguments.
    - workloadId - System.String: Workload ID.
    - snapshotIds - list of System.Strings: List of snapshot IDs.
- Returns CheckArchivedSnapshotsLockedReply.
### checklabelrulenameuniqueness
Returns whether a label rule name is unused for the given object type.

- There are 2 arguments.
    - ruleName - System.String: Name for the rule
    - objectType - CloudNativeLabelObjectType: Type of managed object on which label rule will be applied.
- Returns IsCloudNativeTagRuleNameUniqueReply.
### checkrequiredpermissionsforfeature
Checks whether Rubrik has the permissions a feature needs on a cloud
account.

- There are 2 arguments.
    - cloudNativeAccountId - System.String: Cloud-native account ID.
    - featurePermissionCheck - CloudNativeFeatureForPermissionsCheck: Feature for which required permissions have to be checked.
- Returns System.Boolean.
### checktagrulenameuniqueness
Returns whether a tag rule name is unused for the given object type.

- There are 2 arguments.
    - ruleName - System.String: Name for the rule
    - objectType - CloudNativeTagObjectType: Type of managed object on which tag rule will be applied.
- Returns IsCloudNativeTagRuleNameUniqueReply.
### customersettings
Returns the cloud-native customer settings for the calling account. If no
settings have been configured, all toggles default to false.

- The customersettings subcommand takes no arguments.
- Returns CloudNativeCustomerSettings.
### customertags
Retrieves the list of all customer-specified tags and the corresponding value indicating whether resource tags should be overridden by customer-specified tags for a specific cloud type.

- There are 2 arguments.
    - cloudVendor - CloudVendor: Vendor of the cloud account.
    - cloudAccountId - System.String: The Rubrik ID of the cloud account.
- Returns CloudNativeCustomerTagsReply.
### filerecoveryeligiblesnapshots
List of snapshots for which file recovery is feasible.

- There is a single argument of type System.String.
- Returns list of System.Strings.
### gatewaykmskeys
Returns, per region, the ARN of the AWS KMS key Rubrik uses to re-encrypt
snapshots copied into that region.

- The gatewaykmskeys subcommand takes no arguments.
- Returns GetCloudNativeGatewayKmsKeysReply.
### isfilerecoveryfeasible
Returns, for each given snapshot, whether files can be recovered from it.

- There is a single argument of type list of System.Strings.
- Returns ValidateCloudNativeFileRecoveryFeasibilityReply.
### isvalidapplicationname
IsValidCloudNativeApplicationName checks if a given application name is
valid.

- There is a single argument of type IsValidCloudNativeApplicationNameRequest.
- Returns IsValidCloudNativeApplicationNameResponse.
### labelkeys
List of cloud native label keys matched by substring.

- There are 3 arguments.
    - keySubStr - System.String: Key substring to filter by.
    - limit - System.Int32: Number of results to return.
    - objectType - CloudNativeLabelObjectType: Type of managed object on which label rule will be applied.
- Returns list of System.Strings.
### labelrules
Lists the cloud native label rules for an object type, with filtering and
sorting.

- There are 4 arguments.
    - objectType - CloudNativeLabelObjectType: Type of managed object on which label rule will be applied.
    - filters - list of CloudNativeFilters: Fields and values according to which rules will be filtered.
    - sortBy - CloudNativeTagRuleSortByFields: Field according to which rules will be sorted.
    - sortOrder - SortOrder: Sorts the order of results.
- Returns GetCloudNativeLabelRulesReply.
### labelvalues
List of cloud native label values matched by substring.

- There are 4 arguments.
    - valueSubStr - System.String: Value substring to filter by.
    - key - System.String: Key value used only when searching for values.
    - limit - System.Int32: Number of results to return.
    - objectType - CloudNativeLabelObjectType: Type of managed object on which label rule will be applied.
- Returns list of System.Strings.
### objectstoresnapshotregexsearch
Searches the object store snapshot using regex pattern matching on the
directory field.

- There is a single argument of type CloudNativeObjectStoreSnapshotRegexSearchReq.
- Returns CloudNativeObjectStoreSnapshotRegexSearchReply.
### rbainstallers
Fetches the URLs for the windows, linux and debian RBA installers.

- The rbainstallers subcommand takes no arguments.
- Returns RbaInstallerUrls.
### snapshotdetailsforrecovery
Details of snapshot types available for recovery.

- There is a single argument of type System.String.
- Returns CloudNativeSnapshotDetailsForRecoveryReply.
### snapshots
Lists the files and folders under a path in a cloud native snapshot whose
names start with the given prefix.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - snapshotFid - System.String: ID of the snapshot to be searched or browsed.
    - path - System.String: The path under which you want your search to run.
    - searchPrefix - System.String: Name prefix to search for files within a snapshot.
- Returns SnapshotFileConnection.
### snapshottypedetails
Returns the snapshot types available for the given snapshot.

- There is a single argument of type System.String.
- Returns CloudNativeSnapshotTypeDetailsReply.
### sqlserversetupscript
Returns the script to setup backup for a SQL Server database.

- There is a single argument of type CloudNativeObjectType.
- Returns CloudNativeSqlServerSetupScript.
### tagkeys
List of cloud native tag keys matched by substring.

- There are 4 arguments.
    - keySubStr - System.String: Key substring to filter by.
    - limit - System.Int32: Number of results to return.
    - objectType - CloudNativeTagObjectType: Type of managed object on which tag rule will be applied.
    - maxCacheStalenessSeconds - System.Int32: Maximum tag-cache staleness the caller tolerates, in seconds. 0 uses the cache as-is; a positive value forces a fresh DB read (and cache refresh) when the cache is older than this.
- Returns list of System.Strings.
### tagrules
Lists the cloud native tag rules for an object type, with filtering and
sorting.

- There are 4 arguments.
    - objectType - CloudNativeTagObjectType: Type of managed object on which tag rule will be applied.
    - filters - list of CloudNativeFilters: Fields and values according to which rules will be filtered.
    - sortBy - CloudNativeTagRuleSortByFields: Field according to which rules will be sorted.
    - sortOrder - SortOrder: Sorts the order of results.
- Returns GetCloudNativeTagRulesReply.
### tagrulesobjecttype
Returns the object type a cloud native tag rule applies to.

- There is a single argument of type GetCloudNativeTagRulesObjectTypeReq.
- Returns GetCloudNativeTagRulesObjectTypeReply.
### tagvalues
List of cloud native tag values matched by substring.

- There are 5 arguments.
    - valueSubStr - System.String: Value substring to filter by.
    - key - System.String: Key value used only when searching for values.
    - limit - System.Int32: Number of results to return.
    - objectType - CloudNativeTagObjectType: Type of managed object on which tag rule will be applied.
    - maxCacheStalenessSeconds - System.Int32: Maximum tag-cache staleness the caller tolerates, in seconds. 0 uses the cache as-is; a positive value forces a fresh DB read (and cache refresh) when the cache is older than this.
- Returns list of System.Strings.
### workloadversionedfiles
Lists the files and folders in a cloud native workload whose name or path
starts with the given text.

- There are 6 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - snappableId - System.String: ID of the workload.
    - searchQuery - System.String: Specify either the name or path prefix argument to search for files within a workload.
- Returns CloudNativeVersionedFileConnection.
