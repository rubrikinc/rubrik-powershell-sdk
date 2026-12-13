# New-RscQuerySnapshot
## Subcommands
### applicationconfigdownloadlink
Get a download link for a config snapshot of a cloud native application.
Returns a pre-signed URL for downloading the snapshot.

- There is a single argument of type ApplicationConfigSnapshotDownloadLinkRequest.
- Returns ApplicationConfigSnapshotDownloadLinkResponse.
### browsefilelist
Returns a list files whose name is prefixed by the query in the given
snapshot.

- There are 8 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - snapshotFid - System.String: Snapshot persistent UUID in RSC.
    - path - System.String: The path under which you want your search to run.
    - searchPrefix - System.String: Prefix arg for searching for files within a snapshot.
    - isPrefixSearch - System.Boolean: Determines whether to use a prefix search.
- Returns SnapshotFileConnection.
### byids
Returns the details for the passed snapshot IDs.

- There are 3 arguments.
    - snapshotFids - list of System.Strings: List of snapshot UUIDs.
    - shouldShowSnapshotRetentionInfo - System.Boolean: Specifies whether to show snapshot retention.
    - snapshotLocationView - SnapshotLocationView: Filter for per-location entries in snapshot retention info. Defaults to EXCLUDE_EXPIRED when omitted.
- Returns list of GenericSnapshots.
### closesttopointintime
Details of the unexpired snapshot closest to the specified point in time for each provided workload ID.

- There are 14 arguments.
    - beforeTime - DateTime: Specifies the time at which or before which the snapshot was taken.
    - afterTime - DateTime: Specifies the time at which or after which the snapshot was taken.
    - snappableIds - list of System.Strings: Workload FIDs.
    - includeLinked - System.Boolean: Specifies whether the retrieved snapshots should include the linked snapshots.
    - ignoreActiveWorkloadCheck - System.Boolean: Specifies whether to ignore the active workload check.
    - excludeQuarantined - System.Boolean: Specifies whether to exclude quarantined snapshots.
    - excludeAnomalous - System.Boolean: Specifies whether to exclude anomalous snapshots.
    - quarantinedOnly - System.Boolean: Specifies whether to only include quarantined snapshots.
    - anomalousOnly - System.Boolean: Specifies whether to only include anomalous snapshots.
    - getFullDetails - System.Boolean: Specifies whether to include full snapshot workload details.
    - excludeReplica - System.Boolean: Specifies whether to exclude replica snapshots.
    - shouldExcludeNonIndexed - System.Boolean: Specifies whether to exclude non-indexed snapshots.
    - excludeArchivalLocationTypes - list of System.Strings: List of archival location types that, if a snapshot is stored in them, will exclude the snapshot from query results.
    - archivalLocationId - System.String: Filter snapshots by archival location ID. Only snapshots stored at this archival location will be returned. If the value is null, no filter is applied.
- Returns list of ClosestSnapshotSearchResults.
### clouddirect
Returns a NAS Cloud Direct snapshot by ID.

- There is a single argument of type System.String.
- Returns CloudDirectSnapshot.
### clouddirectexclusions
Retrieves the full exclusion list for the input Cloud Direct snapshot ID.

- There is a single argument of type System.String.
- Returns CloudDirectSnapshotExclusions.
### clouddirects
Returns a list of NAS Cloud Direct snapshots.

- There are 6 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - filter - list of CloudDirectSnapshotsFilterInputs: Filter for NAS Cloud Direct snapshots.
    - sortBy - CloudDirectSnapshotsSortByInput: Sort NAS Cloud Direct snapshots.
- Returns CloudDirectSnapshotConnection.
### devopsobjectswithclosest
Lists the DevOps objects of one type under an Azure DevOps project or
a GitHub organization, and returns each object's latest completed
snapshot taken at or before a point in time. Archived objects are not
returned. Use this to pick the snapshot to recover for every object
under a parent as of the same point in time. Results are ordered by
object ID and support forward pagination only (first and after).

- There are 9 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - parentId - System.String: ID of the parent object: an Azure DevOps project for
AZURE_DEVOPS_REPOSITORY, AZURE_DEVOPS_PROJECT_FIXED_OBJECT, and
AZURE_DEVOPS_PROJECT_ARTIFACTS_FIXED_OBJECT, or a GitHub organization
for GITHUB_REPOSITORY and GITHUB_ORG_PACKAGES_FIXED_OBJECT.
    - objectType - ManagedObjectType: Type of objects to list: AZURE_DEVOPS_REPOSITORY,
AZURE_DEVOPS_PROJECT_FIXED_OBJECT,
AZURE_DEVOPS_PROJECT_ARTIFACTS_FIXED_OBJECT, GITHUB_REPOSITORY, or
GITHUB_ORG_PACKAGES_FIXED_OBJECT.
    - pointInTime - DateTime: Point in time to resolve snapshots for. Each
object's closestSnapshot is its latest completed snapshot at or
before this time.
    - selection - DevOpsObjectSelection: Optional filter that limits the results to, or
excludes, specific object IDs. When unset, all objects are returned.
    - filters - list of DevOpsQueryFilters: Optional field filters, for example a name substring.
- Returns DevOpsObjectWithClosestSnapshotConnection.
### emailsearch
SearchSnapshotEmails returns a paginated, GraphQL-shaped list of
mailbox folders and emails inside a single snapshot. Encapsulates
the snapshot-expiry data check and the mailbox response shaping
previously performed in the GraphQL resolver
`snapshotEmailSearch`.

- There are 8 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - snappableFid - System.String: The FID for the workload.
    - snapshotFid - System.String: The ID of the snapshot.
    - orgId - System.String: Org UUID.
    - searchFilter - SearchFilter: search filters
- Returns O365ExchangeObjectConnection.
### eventsearch
SearchSnapshotEvents returns a paginated, GraphQL-shaped list of
calendar folders and events inside a single snapshot.
Encapsulates the snapshot-expiry data check and the calendar
response shaping previously performed in the GraphQL resolver
`snapshotEventSearch`.

- There are 8 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - snappableFid - System.String: The FID for the workload.
    - snapshotFid - System.String: The ID of the snapshot.
    - orgId - System.String: Org UUID.
    - calendarSearchFilter - CalendarSearchFilter: Search filter for calendar search.
- Returns O365ExchangeObjectConnection.
### filesdelta
Browse or search the given path for files and directories along with their deltas in a given snapshot.

- There are 8 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - path - System.String: The path under which you want your search to run.
    - snapshotFid - System.String: Snapshot persistent UUID in RSC.
    - filter - SnapshotDeltaFilterInput: Filter snapshot delta based on delta types.
    - searchPrefix - System.String: Prefix arg for searching for files within a snapshot.
    - quarantineFilters - list of QuarantineFilters: Filter entries based on quarantine status of the entries in the base snapshot.
    - workloadFieldsArg - WorkloadFieldsInput: Workload fields in BrowseSnapshotFileDelta request.
- Returns SnapshotFileDeltaConnection.
### filesdeltav2
Browse or search the given path for files and directories along with their deltas in a given snapshot.

- There are 12 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - path - System.String: The path under which you want your search to run.
    - snapshotFid - System.String: Snapshot persistent UUID in RSC.
    - filter - SnapshotDeltaFilterInput: Filter snapshot delta based on delta types.
    - searchPrefix - System.String: Prefix arg for searching for files within a snapshot.
    - quarantineFilters - list of QuarantineFilters: Filter entries based on quarantine status of the entries in the base snapshot.
    - sensitiveDataDiscoveryFilters - SensitiveDataDiscoveryFiltersInput: Filters for sensitive data discovery results.
    - sort - FileResultSortInput: Sorts to apply when listing file results.
    - workloadFieldsArg - WorkloadFieldsInput: Workload fields in BrowseSnapshotFileDelta request.
- Returns SnapshotFileDeltaV2Connection.
### fileset
Get information for a fileset snapshot

Supported in v5.0+
Retrieve summary information for a fileset snapshot by specifying the snapshot ID.

- There are 2 arguments.
    - id - System.String: ID of snapshot.
    - verbose - System.Boolean: Whether or not to retrieve verbose fileset snapshot information. The performance of this endpoint will decrease if set to true.
- Returns FilesetSnapshotDetail.
### filesetfiles
Lists the files and folders at a path inside a fileset snapshot, sorted by name.

- There are 4 arguments.
    - id - System.String: ID of snapshot.
    - limit - System.Int32: Maximum number of entries in the response.
    - offset - System.Int32: Starting position in the list of path entries contained in the query results, sorted by lexicographical order. The response includes the specified numbered entry and all higher numbered entries.
    - path - System.String: The absolute path of the starting point for the directory listing.
- Returns BrowseResponseListResponse.
### fusioncomputemisseds
Retrieve details about missed snapshots for a virtual machine

Supported in v9.6+
Retrieve the time of day when the snapshots were missed to a specific FusionCompute virtual machine.

- There is a single argument of type FusionComputeMissedSnapshotsInput.
- Returns MissedSnapshotListResponse.
### fusioncomputeresourcespec
Retrieve the resource specification from a FusionCompute snapshot.

- There is a single argument of type FusionComputeSnapshotResourceSpecInput.
- Returns FusionComputeSnapshotResourceSpecReply.
### legalholdsnappable
List of legal hold snapshots for a workload.

- There are 5 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - input - LegalHoldSnapshotsForSnappableInput: Query legal hold snapshots for a workload.
- Returns LegalHoldSnapshotDetailConnection.
### listdifffilesfor
List files with their deltas in a given snapshot, with optional search string filtering.

- There are 10 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - snapshotFid - System.String: Snapshot persistent UUID in RSC.
    - searchString - System.String: Optional search string to filter files by filename.
    - filter - SnapshotDeltaFilterInput: Filter snapshot delta based on delta types.
    - quarantineFilters - list of QuarantineFilters: Filter entries based on quarantine status of the entries in the base snapshot.
    - sensitiveDataDiscoveryFilters - SensitiveDataDiscoveryFiltersInput: Filters for sensitive data discovery results.
    - sort - FileResultSortInput: Sorts to apply when listing file results.
- Returns SnapshotFileDeltaV2Connection.
### newestforclouddirectobject
Returns the newest snapshot for a Cloud Direct object, such as a share or bucket.
The results can be optionally filtered by target ID.

- There are 2 arguments.
    - workloadId - System.String: The ID of the workload.
    - cloudDirectTargetId - System.String: The NAS Cloud Direct target ID.
- Returns CloudDirectSnapshot.
### oldestforclouddirectobject
Returns the oldest snapshot for a Cloud Direct object, such as a share or bucket.
The results can be optionally filtered by target ID.

- There are 2 arguments.
    - workloadId - System.String: The ID of the workload.
    - cloudDirectTargetId - System.String: The NAS Cloud Direct target ID.
- Returns CloudDirectSnapshot.
### onedrivesearch
Returns OneDrive folders and files inside a single snapshot, merged
as a single O365OnedriveObject interface list (folders then files).

- There are 8 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - snappableFid - System.String: The FID for the workload.
    - snapshotFid - System.String: The ID of the snapshot.
    - orgId - System.String: Org UUID.
    - onedriveSearchFilter - OnedriveSearchFilter: Optional OneDrive search filter.
- Returns O365OnedriveObjectConnection.
### polaris
Returns the RSC snapshot according to ID.

- There is a single argument of type System.String.
- Returns PolarisSnapshot.
### possiblelocationsforobjects
Returns all valid locations where unexpired snapshots of the input
objects are present, including both RSC (MBL archival groups) and CDM
snapshot locations. The returned snapshotCount per location is
aggregated across all input objects.

For a per-(object, location) snapshot count breakdown of the same
input objects, see snapshotSummariesByLocationForObjects.

- There is a single argument of type GetPossibleSnapshotLocationsForObjectsInput.
- Returns GetPossibleSnapshotLocationsForObjectsResp.
### pvcs
All PVCs in a snapshot.

- There are 3 arguments.
    - snapshotId - System.String: The snapshot ID.
    - snappableId - System.String: The FID of the workload.
    - isReplica - System.Boolean: Specifies if the snapshot is a replica snapshot.
- Returns list of PvcInformations.
### quarantineddetails
Quarantine details of all snapshots.

- There are 2 arguments.
    - snapshotIds - list of System.Strings: List of snapshot IDs.
    - shouldIncludeRecoveryInfo - System.Boolean: Specifies whether to include clean-version recovery details for each quarantined file.
- Returns list of QuarantineSpecs.
### querypurestorageprotectiongroup
Get list of snapshots of a Pure Storage protection group

Supported in v9.6+
Retrieve summary information for the snapshots of a Pure Storage protection group.

- There is a single argument of type QueryPureStorageProtectionGroupSnapshotInput.
- Returns PureStorageProtectionGroupSnapshotSummaryListResponse.
### results
Returns snapshot results for a workload.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - snappableFid - System.String: FID of the workload to query.
    - startTimeMs - System.Int64: Begin time of the range (in milliseconds since epoch)
    - endTimeMs - System.Int64: End time of the range (in milliseconds since epoch)
- Returns SnapshotResultConnection.
### snappablelist
Returns a list of snapshots for a workload.

- There are 15 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - workloadId - System.String: The FID of the workload.
    - snapshotFilter - list of SnapshotQueryFilterInputs: Filters for snapshot connection.
    - sortOrder - SortOrder: Sorts the order of results.
    - sortBy - SnapshotQuerySortByField: Sorts snapshots by field.
    - timeRange - TimeRangeInput: Time range input.
    - ignoreActiveWorkloadCheck - System.Boolean: Specifies whether to ignore the active workload check.
    - showSnapshotRetentionInfo - System.Boolean: Specifies whether to show retention information of snapshots of RSC native workloads.
    - includeOnlySourceSnapshots - System.Boolean: Specifies whether to include source snapshots or not. If its true, response will contain only source snapshots.
    - shouldExcludeCdmSnapshotRetentionInfo - System.Boolean: Specifies whether to show snapshot retention for snapshots of CDM workloads.
    - shouldShowCdmSnapshotLocationInfoArg - System.Boolean: Specifies whether to show snapshot location information.
    - snapshotLocationView - SnapshotLocationView: Filter for per-location entries in snapshot retention info. Defaults to EXCLUDE_EXPIRED when omitted.
- Returns GenericSnapshotConnection.
### snappableslist
Returns list of snapshots for a list of workloads.

- There are 14 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - snappableIds - list of System.Strings: Workload FIDs.
    - snapshotFilter - list of SnapshotQueryFilterInputs: Filters for snapshot connection.
    - sortOrder - SortOrder: Sorts the order of results.
    - sortBy - SnapshotQuerySortByField: Sorts snapshots by field.
    - timeRange - TimeRangeInput: Time range input.
    - ignoreActiveWorkloadCheck - System.Boolean: Specifies whether to ignore the active workload check.
    - includeOnlySourceSnapshots - System.Boolean: Specifies whether to include source snapshots or not. If its true, response will contain only source snapshots.
    - shouldExcludeCdmSnapshotRetentionInfo - System.Boolean: Specifies whether to show snapshot retention for snapshots of CDM workloads.
    - shouldShowCdmSnapshotLocationInfoArg - System.Boolean: Specifies whether to show snapshot location information.
    - snapshotLocationView - SnapshotLocationView: Filter for per-location entries in snapshot retention info. Defaults to EXCLUDE_EXPIRED when omitted.
- Returns GenericSnapshotConnection.
### snappableswithlegalholdssummary
List of workloads with legal hold snapshots.

- There are 5 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - input - SnappablesWithLegalHoldSnapshotsInput: Input to retrieve workloads with legal hold snapshots.
- Returns LegalHoldSnappableDetailConnection.
### snapshot
Returns a single snapshot by snapshot forever UUID and cluster UUID.
In case cluster UUID is not provided, the snapshot forever UUID is used to
resolve it. Cluster UUID is beneficial for fetching the same snapshot in
a different replication target Rubrik cluster.

- There are 2 arguments.
    - snapshotFid - System.String: Snapshot persistent UUID in RSC.
    - clusterUuid - System.String: The Rubrik cluster ID to resolve the snapshot in.
- Returns CdmSnapshot.
### sofclouddirectbucket
Returns a list of NAS Cloud Direct snapshots for a bucket.

- There are 10 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - workloadId - System.String: The FID of the workload.
    - snapshotFilter - list of SnapshotQueryFilterInputs: Filters for snapshot connection.
    - sortOrder - SortOrder: Sorts the order of results.
    - sortBy - SnapshotQuerySortByField: Sorts snapshots by field.
    - timeRange - TimeRangeInput: Time range input.
    - cloudDirectTargetId - System.String: The NAS Cloud Direct target ID.
- Returns CloudDirectSnapshotConnection.
### sofclouddirectshare
Returns a list of NAS Cloud Direct snapshots for a share.

- There are 10 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - workloadId - System.String: The FID of the workload.
    - snapshotFilter - list of SnapshotQueryFilterInputs: Filters for snapshot connection.
    - sortOrder - SortOrder: Sorts the order of results.
    - sortBy - SnapshotQuerySortByField: Sorts snapshots by field.
    - timeRange - TimeRangeInput: Time range input.
    - cloudDirectTargetId - System.String: The NAS Cloud Direct target ID.
- Returns CloudDirectSnapshotConnection.
### ssecurityinfo
Returns security information (anomaly, malware, quarantine) for snapshots of
the given workloads.

- There are 9 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - workloadIds - list of System.Strings: List of workload IDs for which to retrieve snapshot security information.
    - startTime - DateTime: Optional filter to consider only snapshots at or after this time.
    - endTime - DateTime: Optional filter to consider only snapshots at or before this time.
    - sortOrder - SortOrder: Sort order based on timestamp.
    - includeThreatHunts - System.Boolean: Include threat hunt information in results.
- Returns SnapshotSecurityInfoConnection.
### summariesbylocationforobjects
Returns the snapshot summary (which is the count of unexpired
snapshots only, for now) for each (object, location) pair in the
cross product of input objectIds and locationIds. Pairs with no
snapshots are returned with snapshotCount=0. Currently implemented
for CDM objects only; non-CDM objects in the input are rejected.

Companion to possibleSnapshotLocationsForObjects, which returns a
deduplicated list of locations aggregated across input objects.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - objectIds - list of System.Strings: Object IDs to retrieve per-location snapshot
summaries for. Maximum 100 IDs per request.
    - locationIds - list of System.Strings: Location IDs to include in the per-object
breakdown. Maximum 50 IDs per request. Each ID uses the same form
returned by possibleSnapshotLocationsForObjects and accepted by
deleteSnapshotsOfObjects, so callers can round-trip these IDs
directly between the list, summary, and delete operations.
    - objectNameFilter - System.String: Optional case-insensitive substring matched
against the resolved object name. When non-empty, the response only
includes the input objectIds whose name contains this substring.
- Returns SnapshotSummaryByObjectAndLocationConnection.
### totalclouddirectobject
Retrieves the total count of snapshots for a Cloud Direct object.
The results can be filtered optionally by target ID.

- There is a single argument of type TotalSnapshotsForCloudDirectObjectReq.
- Returns TotalSnapshotsForCloudDirectObjectReply.
### unmanagedobject
List of snapshots for unmanaged objects.

- There are 5 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - input - QueryUnmanagedObjectSnapshotsV1Input: Input for V1QueryUnmanagedObjectSnapshotsV1.
- Returns SnapshotSummaryConnection.
### vappinstantrecoveryoptions
Get Instant Recovery information

Supported in v6.0+
Retrieve the available vApp network connections and the default vApp network connection for the virtual machines in a vApp snapshot. Use this information to configure an Instant Recovery of specified virtual machines in the vApp snapshot.

- There is a single argument of type VappSnapshotInstantRecoveryOptionsInput.
- Returns VappInstantRecoveryOptions.
### vapptemplateexportoptions
Get Export information for a vApp template snapshot

Supported in v5.1+
Retrieve the available choices vApp template storage profile and organization vDC choices in case of exporting to either original organization vDC defaults of the target catalog. In case advanced option of manually deciding org vdc is preferred, this also provides available storage profile choices.

- There is a single argument of type VappTemplateSnapshotExportOptionsInput.
- Returns VappTemplateExportOptionsUnion.
