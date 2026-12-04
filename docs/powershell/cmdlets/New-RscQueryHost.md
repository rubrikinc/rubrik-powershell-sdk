# New-RscQueryHost
## Subcommands
### diagnosis
Returns the connectivity status between a host and its Rubrik cluster.

- There is a single argument of type System.String.
- Returns HostDiagnosisSummary.
### failovergroup
Get all hosts for a given failover group.

- There are 6 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - failoverGroupId - System.String: Failover group ID to get hosts for.
    - filter - FailoverGroupHostFilter: Filters to apply to the query.
- Returns FailoverGroupHostConnection.
### forfailovergroup
Get hosts eligible for adding to a failover group.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - primaryClusterId - System.String: Primary cluster ID.
    - secondaryClusterId - System.String: Secondary cluster ID.
    - filter - HostsForFailoverGroupFilter: Filters to apply to the query.
- Returns HostForFailoverGroupConnection.
### fusioncompute
Summary of a FusionCompute host.

- There is a single argument of type System.String.
- Returns FusionComputeHost.
### fusioncomputehosts
Summary of all FusionCompute hosts.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - filter - list of Filters: Hierarchy object filter.
    - sortBy - HierarchySortByField: Sort hierarchy objects according to the hierarchy field.
    - sortOrder - SortOrder: Sorts the order of results.
- Returns FusionComputeHostConnection.
### physicalhost
Details of a physical host for a given ID.

- There is a single argument of type System.String.
- Returns PhysicalHost.
### physicalhosts
Get list of physical hosts.

- There are 9 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - hostRoot - HostRoot: Host root type.
    - sortBy - HierarchySortByField: Sort hierarchy objects according to the hierarchy field.
    - sortOrder - SortOrder: Sorts the order of results.
    - filter - list of Filters: Hierarchy object filter.
    - isBulkPolicyAssignmentFlow - System.Boolean: Bulk policy assignment request.
- Returns PhysicalHostConnection.
### rbsnetworklimit
Get RBS network throttle limits for a host.

- There is a single argument of type System.String.
- Returns GetHostRbsNetworkThrottleResponse.
### search
Search a host's file or path index.

- There are 2 arguments.
    - id - System.String: ID of the host to search.
    - path - System.String: The path query. Either path prefix or filename prefix.
- Returns SearchResponseListResponse.
### share
Returns the details of a host share.

- There is a single argument of type System.String.
- Returns HostShare.
### shares
Lists the host shares the caller can view.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortBy - HierarchySortByField: Field to sort by; results are sorted only when sortOrder is also set.
    - sortOrder - SortOrder: Sorts the order of results.
    - filter - list of Filters: Filters the results by object fields. Supported fields: NAME, NAME_EXACT_MATCH, NAME_PREFIX, IS_RELIC, IS_GHOST, IS_ARCHIVED, CLUSTER_ID, IS_REPLICATED, and HOST_SHARE_MIGRATION_STATUS. Ghost objects and hidden replicas are excluded unless IS_GHOST or IS_REPLICATED is set.
- Returns HostShareConnection.
