# New-RscQueryArchival
## Subcommands
### archivalperobjectinfo
Lists archival information for every object across all archival locations the caller can view, with one row per object and location pair. An object archived to several locations has one row for each location.

- There are 9 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortOrder - SortOrder: Sorts the order of results.
    - sortBy - ArchivalPerObjectInfoSortByField: Specifies the field by which the list of archival object info will be sorted.
    - filter - list of ArchivalPerObjectInfoFilterInputs: Specifies how to filter the list of archival object info.
    - activeOnly - System.Boolean: When true (default), excludes deleted objects. Pass false to include them.
    - useCase - ArchivalEntityUseCaseType: Which archival locations to include: cloud-native, data center (Rubrik cluster), or NAS Cloud Direct. Other values are rejected.
- Returns ArchivalObjectInfoConnection.
### bandwidthstats
Returns a time series of archival bandwidth on a Rubrik cluster for one archival location, or summed over all of them when no location is given. Choose incoming, outgoing, or both.

- There is a single argument of type ArchivalBandwidthStatsInput.
- Returns ArchivalBandwidthStatsReply.
### cnpgroupsencryptiondetails
Lists cloud-native archival groups that use client-side encryption, with
each child location's latest key rotation, master key rekey, and root key
rekey status and the KMS key that protects it. Results are always sorted
by archival group name.

- There are 8 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - nameSearchPrefix - System.String: Text the archival group name contains,
case-insensitive.
    - cloudTypeFilter - list of TargetTypes: Cloud types to include. An empty list includes all
cloud types.
    - sortBy - QueryArchivalLocationsEncryptionDetailsSortByField: Ignored; results are always sorted by name.
    - sortOrder - SortOrder: Order (ascending or descending) for the returned
archival groups.
- Returns CnpArchivalGroupEncryptionDetailsConnection.
### entities
Lists all the user-created archival entities. This includes data center archival targets and cloud-native archival target mappings.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - filter - list of ArchivalEntityFilterInputs: Specifies how to filter the list of archival entities.
    - sortBy - ArchivalEntityQuerySortByField: Specifies the field by which the list of archival entities will be sorted.
    - sortOrder - SortOrder: Sorts the order of results.
- Returns ArchivalEntityConnection.
### failovergrouplocations
Get all archival locations for a given failover group.

- There are 6 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - failoverGroupId - System.String: Failover Group ID for which archival locations will be retrieved..
    - filter - FailoverGroupArchivalLocationFilter: Filters to apply to the query.
- Returns FailoverGroupArchivalLocationConnection.
### featurepermissionfordatacenterrolebased
Retrieves a list of AWS permissions required for Data Center Role Based Archival that is based on the selected permission groups.

- There is a single argument of type list of PermissionsGroups.
- Returns FeaturePermission.
### hierarchyobjectrecoverytarget
Returns a single hierarchy object to be used as a recovery target. Permission checks are performed against the ProvisionOnInfrastructure operation, not the ViewInventory operation.

- There is a single argument of type System.String.
- Returns HierarchyObject.
### istotpmandatoryintargetversion
Checks whether enabling Time-based, One-Time Password (TOTP) is mandatory in the target Rubrik CDM upgrade version.

- There is a single argument of type System.String.
- Returns System.Boolean.
### locationencryptiondetails
Lists archival locations with their encryption details: key type, encryption status and health, cipher, and the status of the latest key rotation and rekey jobs.

- There are 11 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortOrder - SortOrder: Sorts the order of results.
    - nameSearchPrefix - System.String: Text the archival location name contains.
    - sortBy - QueryArchivalLocationsEncryptionDetailsSortByField: Field to sort by for archival location's encryption details.
    - archivalLocationRekeyStatusFilterArg - list of ArchivalLocationEncryptionJobStatuss: Rekey job statuses to include. Pass an empty list for all.
    - archivalLocationRotationStatusFilterArg - list of ArchivalLocationEncryptionJobStatuss: Key rotation job statuses to include. Pass an empty list for all.
    - archivalLocationKeyTypeFilterArg - list of ArchivalLocationEncryptionKeyTypes: Key types to include. Pass an empty list for all.
    - archivalLocationEncryptionStatusFilterArg - list of ArchivalLocationEncryptionStatusFilters: Encryption statuses to include. Pass an empty list for all.
- Returns ArchivalLocationEncryptionDetailsConnection.
### locationforecastrefreshstatus
Returns whether an archival-forecast refresh is currently in
progress for the caller's account.

- The locationforecastrefreshstatus subcommand takes no arguments.
- Returns ArchivalLocationForecastRefreshStatus.
### locationforecasts
Returns forecasted archival storage for the requested locations.
Data is aggregated per location across all protected objects.

- There is a single argument of type list of System.Strings.
- Returns list of ArchivalLocationForecasts.
### locationlag
Retrieves a historical time series of archival location lag.

- There is a single argument of type GetLocationArchivalLagReq.
- Returns list of ArchivalLags.
### locationsforfailovergroup
Retrieve archival locations eligible for adding to a failover
group.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - primaryClusterId - System.String: Primary cluster ID.
    - secondaryClusterId - System.String: Secondary cluster ID.
    - filter - ArchivalLocationsForFailoverGroupFilter: Filters to apply to the query.
- Returns ArchivalLocationForFailoverGroupConnection.
### migration
Retrieves the current migration status and target location
details for a given source archival location.

- There is a single argument of type System.String.
- Returns ArchivalMigrationInfo.
### oktacrosstenanttargetvalidation
Reports the entity types in the source snapshot that the destination Okta
tenant cannot accept because it lacks the required license. An empty result
means the destination can accept everything in the snapshot.

- There are 4 arguments.
    - destinationOrgId - System.String: RSC org ID of the destination Okta tenant to check
the restore against.
    - snapshotId - System.String: ID of the source snapshot being validated for restore into
the destination tenant.
    - isWorkflowsRecovery - System.Boolean: When set, only the destination's credentials are
verified; the snapshot-content and license-compatibility checks are
skipped.
    - recoveryType - OktaCrossTenantRecoveryType: The kind of recovery being validated for. It is
accepted but not used yet, so validation behaves the same whatever
it is set to.
- Returns ValidateOktaCrossTenantTargetReply.
### perobjectinfo
Get archival information for all objects with data archived to the specified location.

- There are 8 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortOrder - SortOrder: Sorts the order of results.
    - sortBy - ArchivalPerObjectInfoSortByField: Specifies the field by which the list of archival object info will be sorted.
    - filter - list of ArchivalPerObjectInfoFilterInputs: Specifies how to filter the list of archival object info.
    - input - System.String: ID of the archival location.
- Returns ArchivalObjectInfoConnection.
### rcslocationsconsumptionstats
Returns blob capacity, ingress, and egress statistics for the given Rubrik
Cloud Vault Azure archival locations, optionally with 90 days of capacity
history.

- There is a single argument of type RcsConsumptionStatsInput.
- Returns RcsAzureArchivalLocationsConsumptionStatsOutput.
### readerinfo
Returns the details needed to connect, refresh, or delete a reader
location for an archival location managed by Rubrik Security Cloud. The
location can be an owner or a reader location.

- There is a single argument of type GetArchivalReaderInfoReq.
- Returns GetArchivalReaderInfoResp.
### storageusage
Storage usage of an archival location.

- There are 2 arguments.
    - input - System.String: ID of the archival location.
    - lookBackWindow - LookBackWindow: How far back to report storage usage.
- Returns list of ArchivalStorageUsages.
### target
Returns one archival location. Includes the AWS KMS key assignment for
locations managed by Rubrik Security Cloud that use a customer-managed
AWS KMS key, and the immutability mode for NAS Cloud Direct locations.

- There is a single argument of type System.String.
- Returns Target.
### targetmapping
Returns one archival group (target mapping).

- There is a single argument of type System.String.
- Returns TargetMapping.
### targetmappings
List all target mappings.

- There are 5 arguments.
    - sortBy - ArchivalGroupQuerySortByField: Specification on how to sort a list of target mappings.
    - sortOrder - SortOrder: Sorts the order of results.
    - filter - list of TargetMappingFilterInputs: Specification on how to filter a list of target mappings.
    - contextFilter - ContextFilterTypeEnum: Specifies the context filter to use.
    - isRcsStatsRequired - System.Boolean: True to include Rubrik Cloud Vault Azure storage statistics in the response.
- Returns list of TargetMappings.
### targets
All archival locations.

- There are 8 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortBy - ArchivalLocationQuerySortByField: Specifies the field by which the list of targets will be sorted.
    - sortOrder - SortOrder: Sorts the order of results.
    - filter - list of TargetFilterInputs: Specifies how to filter the list of targets.
    - contextFilter - ContextFilterTypeEnum: Specifies the context filter to use.
- Returns TargetConnection.
