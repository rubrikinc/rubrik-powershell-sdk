# New-RscQueryActiveDirectory
## Subcommands
### asyncrequeststatus
Returns the status of an asynchronous Active Directory job on a Rubrik cluster, such as a domain controller snapshot, Live Mount, unmount, restore, download, or domain refresh.

- There is a single argument of type ActiveDirectoryAsyncRequestStatusInput.
- Returns AsyncRequestStatus.
### dcobjecttypes
Returns the distinct Active Directory object types observed in a snapshot
comparison session.

sessionId is required. dcId is not supported yet and must be empty.

- There are 2 arguments.
    - sessionId - System.Int64: Comparison session whose observed object classes to return.
    - dcId - System.String: Domain controller whose object classes to return.
- Returns list of System.Strings.
### domain
Summary of the given Active Directory domain.

- There is a single argument of type System.String.
- Returns ActiveDirectoryDomain.
### domaincontroller
Summary of the given Active Directory domain controller.

- There is a single argument of type System.String.
- Returns ActiveDirectoryDomainController.
### domaincontrollers
Summary of all Active Directory domain controllers.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortBy - HierarchySortByField: Sort hierarchy objects according to the hierarchy field.
    - sortOrder - SortOrder: Sorts the order of results.
    - filter - list of Filters: Hierarchy object filter.
- Returns ActiveDirectoryDomainControllerConnection.
### domains
Summary of all Active Directory domains.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortBy - HierarchySortByField: Sort hierarchy objects according to the hierarchy field.
    - sortOrder - SortOrder: Sorts the order of results.
    - filter - list of Filters: Hierarchy object filter.
- Returns ActiveDirectoryDomainConnection.
### forestcleanrecoverysnapshots
Get clean recovery snapshots for Active Directory forest recovery for each domain.

- There are 4 arguments.
    - snapshotBeforeTime - DateTime: ISO timestamp to find snapshots before this time.
    - recoveryTarget - AdForestRecoveryTargetType: Type of recovery target - ORIGINAL or ALT hosts.
    - filter - list of Filters: Hierarchy object filter.
    - excludeLatestSnapshot - System.Boolean: When true, each domain controller's newest unexpired, non-replica snapshot is removed from the candidates, regardless of snapshotBeforeTime. Used by Clean Recovery, which reserves that snapshot as the incident snapshot.
- Returns ActiveDirectoryForestCleanRecoverySnapshots.
### forestrestorestatus
Returns the status of one forest recovery job, with its step details and the latest ad hoc job, if any. Use
bulkActiveDirectoryForestRestoreStatus for several jobs.

- There is a single argument of type System.String.
- Returns ForestRestoreJobStatus.
### forests
Lists the Active Directory forests protected by Rubrik, with paging, sorting, and filtering.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortBy - HierarchySortByField: Sort hierarchy objects according to the hierarchy field.
    - sortOrder - SortOrder: Sorts the order of results.
    - filter - list of Filters: Hierarchy object filter.
- Returns ActiveDirectoryForestConnection.
### objectdiff
Get the difference between attributes in Active Directory (AD) objects between two snapshots or against live AD.

- There are 7 arguments.
    - dnt - System.Int32: The Distinguished Name Tag (DNT) of the Active Directory object which would be used for calculating the diff.
    - snapshotId1 - System.String: Snapshot of the Active Directory domain controller from which the object's attributes would be compared with the another snapshot. This should be 00000000-0000-0000-0000-000000000000 in case comparison has to be done with live AD.
    - snapshotId2 - System.String: Snapshot of the Active Directory domain controller from which the object's attributes would be compared with the another snapshot. This should be 00000000-0000-0000-0000-000000000000 in case comparison has to be done with live AD.
    - attributes - list of System.Strings: Only return attributes specified in this field.
    - shouldReportOnlyChangedAttrs - System.Boolean: Specifies whether to report only attributes whose values have changed.
    - shouldReportOnlyChangedValues - System.Boolean: Specifies whether to report only changed values for an attribute in the object diff.
    - alternateDcId - System.String: Specifies the Domain Controller ID of an alternate domain controller used for calculating the diff.
- Returns ActiveDirectoryObjectAttributesDiffResponseListResponse.
### searchsnapshots
Searches the snapshots of a domain controller taken in a date range for Active Directory objects that match the
search string.

- There are 9 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - id - System.String: ID of the Active Directory domain controller that needs to be explored.
    - snapshotAfterDate - DateTime: Searches across the snapshots taken on or after the specified date.
    - snapshotBeforeDate - DateTime: Searches across the snapshots taken on or before the specified date.
    - name - System.String: Search string.
    - activeDirectoryObjectType - ActiveDirectoryObjectType: The supported Active Directory object types.
- Returns ActiveDirectorySnappableSearchResponseConnection.
### snapshotcomparisonjobs
Returns a paginated list of the AD snapshot comparison jobs of one
domain controller, with optional filters.

- There are 9 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - dcId - System.String: Identifier of the domain controller owning the jobs.
    - dateRange - TimeRangeInput: Range the job start time must fall within.
    - sessionId - System.Int64: Comparison session to restrict the listing to.
    - phases - list of ActiveDirectorySnapshotComparisonPhases: Phases to restrict the listing to.
    - status - SnapshotComparisonJobStatusFilter: Status to restrict the listing to.
- Returns ActiveDirectorySnapshotComparisonJobConnection.
### snapshotcomparisonjobsummary
Returns per-change-type counts for a given snapshot comparison session.

- There are 5 arguments.
    - sessionId - System.Int64: Identifier of the snapshot comparison session.
    - objectTypes - list of System.Strings: AD object types to restrict the summary to.
    - ouPaths - list of System.Strings: Organizational-unit paths to restrict the summary to.
    - searchBy - ActiveDirectoryDiffObjectSearchField: Field searchText matches against.
    - searchText - System.String: Case-insensitive substring match on the searchBy field.
- Returns ActiveDirectorySnapshotComparisonJobSummary.
### snapshotdiffjobobjects
Returns a paginated list of AD objects that changed in a snapshot
comparison session.

- There are 10 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sessionId - System.Int64: Identifier of the snapshot comparison session.
    - objectTypes - list of System.Strings: AD object types to restrict the listing to.
    - ouPaths - list of System.Strings: Organizational-unit paths to restrict the listing to.
    - changeTypes - list of ActiveDirectoryDriftChangeTypes: Change types to restrict the listing to.
    - searchBy - ActiveDirectoryDiffObjectSearchField: Field searchText matches against.
    - searchText - System.String: Case-insensitive substring match on the searchBy field.
- Returns ActiveDirectorySnapshotDiffObjectConnection.
### snapshotdiffobjectattributes
Returns the names of the attributes that changed on one AD object in a
snapshot comparison session, once its diff job has succeeded.

- There are 2 arguments.
    - sessionId - System.Int64: Identifier of the snapshot comparison session.
    - objectId - System.Int64: Identifier of the changed AD object within the session.
- Returns list of System.Strings.
### snapshotsearch
Searches a domain controller snapshot for Active Directory objects whose attribute matches the search string,
optionally under a parent object.

- There are 8 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - id - System.String: ID of the snapshot that needs to be explored.
    - dnt - System.Int32: Distinguished Name Tag (DNT) of the parent object to search under.
    - attribute - System.String: Attribute to match against; display name by default.
    - activeDirectoryObjectType - ActiveDirectoryObjectType: The supported Active Directory object types.
    - name - System.String: Search string.
    - locationId - System.String: ID of the archival or replication location.
- Returns ActiveDirectorySnapshotBrowseConnection.
### unifieddomain
Consolidated summary of the given Active Directory domain across Rubrik clusters.

- There are 3 arguments.
    - domainFid - System.String: Domain FID of the Active Directory domain to search.
    - domainSid - System.String: Domain SID of the Active Directory domain to search.
    - includeArchived - System.Boolean: Specifies whether to include archived objects in the results.
- Returns UnifiedActiveDirectoryDomain.
### unifieddomaincontrollers
Lists Active Directory domain controllers across all Rubrik clusters. By default returns only controllers with the
Rubrik Backup Service installed; set the hasAgent filter to change that.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortBy - HierarchySortByField: Sort hierarchy objects according to the hierarchy field.
    - sortOrder - SortOrder: Sorts the order of results.
    - filter - list of Filters: Hierarchy object filter.
- Returns ActiveDirectoryDomainControllerConnection.
### unifieddomains
Consolidated summary of all Active Directory domains across Rubrik clusters.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortBy - HierarchySortByField: Sort hierarchy objects according to the hierarchy field.
    - sortOrder - SortOrder: Sorts the order of results.
    - filter - list of Filters: Hierarchy object filter.
- Returns UnifiedActiveDirectoryDomainConnection.
### unifiedforests
Lists the Active Directory forests across all Rubrik clusters, with paging, sorting, and filtering.

- There are 8 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortBy - HierarchySortByField: Sort hierarchy objects according to the hierarchy field.
    - sortOrder - SortOrder: Sorts the order of results.
    - filter - list of Filters: Hierarchy object filter.
    - includeArchived - System.Boolean: Specifies whether to include archived objects in the results.
- Returns UnifiedActiveDirectoryForestConnection.
