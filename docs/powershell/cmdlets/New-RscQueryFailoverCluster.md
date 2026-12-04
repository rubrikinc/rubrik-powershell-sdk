# New-RscQueryFailoverCluster
## Subcommands
### app
Returns the details of a failover cluster app.

- There is a single argument of type System.String.
- Returns FailoverClusterApp.
### apps
Lists the failover cluster apps under the Linux or Windows host root.

- There are 8 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - hostFailoverClusterRoot - HostFailoverClusterRoot: LINUX_HOST_ROOT or WINDOWS_HOST_ROOT.
    - sortBy - HierarchySortByField: Field to sort by; results are sorted only when sortOrder is also set.
    - sortOrder - SortOrder: Sorts the order of results.
    - filter - list of Filters: Filters the results by object fields. Supported fields: NAME, NAME_EXACT_MATCH, NAME_PREFIX, IS_RELIC, IS_GHOST, IS_ARCHIVED, CLUSTER_ID, IS_REPLICATED, FAILOVER_CLUSTER_APP_CONNECTION_STATUS (Connected or Disconnected), and FAILOVER_CLUSTER_ID (apps under the given failover clusters). Ghost objects and hidden replicas are excluded unless IS_GHOST or IS_REPLICATED is set.
- Returns FailoverClusterAppConnection.
### host
Returns the details of a host failover cluster.

- There is a single argument of type System.String.
- Returns HostFailoverCluster.
### hosts
Lists the host failover clusters under the Linux or Windows host root.

- There are 8 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - hostFailoverClusterRoot - HostFailoverClusterRoot: LINUX_HOST_ROOT or WINDOWS_HOST_ROOT.
    - sortBy - HierarchySortByField: Field to sort by; results are sorted only when sortOrder is also set.
    - sortOrder - SortOrder: Sorts the order of results.
    - filter - list of Filters: Filters the results by object fields. Supported fields: NAME, NAME_EXACT_MATCH, NAME_PREFIX, IS_RELIC, IS_GHOST, IS_ARCHIVED, CLUSTER_ID, IS_REPLICATED, and FAILOVER_CLUSTER_CONNECTION_STATUS (Connected or Disconnected). Ghost objects and hidden replicas are excluded unless IS_GHOST or IS_REPLICATED is set.
- Returns HostFailoverClusterConnection.
### topleveldescendants
Lists the host failover clusters, failover cluster apps, and Linux and Windows filesets under the Linux or Windows host root.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - sortBy - HierarchySortByField: Field to sort by; results are sorted only when sortOrder is also set.
    - sortOrder - SortOrder: Sorts the order of results.
    - typeFilter - list of HierarchyObjectTypeEnums: Object types to include.
    - filter - list of Filters: Filters the results by object fields. Supported fields: NAME, NAME_EXACT_MATCH, NAME_PREFIX, IS_RELIC, IS_GHOST, IS_ARCHIVED, CLUSTER_ID, and IS_REPLICATED. Ghost objects and hidden replicas are excluded unless IS_GHOST or IS_REPLICATED is set.
    - hostFailoverClusterRoot - HostFailoverClusterRoot: LINUX_HOST_ROOT or WINDOWS_HOST_ROOT.
- Returns FailoverClusterTopLevelDescendantTypeConnection.
