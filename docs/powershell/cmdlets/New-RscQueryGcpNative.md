# New-RscQueryGcpNative
## Subcommands
### disk
Returns a GCP persistent disk protected by Rubrik, by its Rubrik ID.

- There is a single argument of type System.String.
- Returns GcpNativeDisk.
### disks
Lists the GCP persistent disks in the GCP projects added to Rubrik.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortBy - GcpNativeDiskSortFields: Sort fields for list of GCP disks.
    - sortOrder - SortOrder: Sorts the order of results.
    - diskFilters - GcpNativeDiskFilters: Filters for list of GCP disks.
- Returns GcpNativeDiskConnection.
### gceinstance
Returns a Google Compute Engine (GCE) instance protected by Rubrik, by its Rubrik ID.

- There is a single argument of type System.String.
- Returns GcpNativeGceInstance.
### gceinstances
Lists the Google Compute Engine (GCE) instances in the GCP projects added to Rubrik.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortBy - GcpNativeGceInstanceSortFields: Sort fields for list of GCP GCE instances.
    - sortOrder - SortOrder: Sorts the order of results.
    - gceInstanceFilters - GcpNativeGceInstanceFilters: Filters for list of GCP GCE instances.
- Returns GcpNativeGceInstanceConnection.
### project
Returns a GCP project added to Rubrik, by its Rubrik ID.

- There is a single argument of type System.String.
- Returns GcpNativeProject.
### projects
Lists the GCP projects added to Rubrik.

- There are 10 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortBy - GcpNativeProjectSortFields: Sort fields for list of GCP projects.
    - sortOrder - SortOrder: Sorts the order of results.
    - projectFilters - GcpNativeProjectFilters: Filters for list of GCP projects.
    - authorizedOperationFilter - Operation: Restricts the list to projects the caller may perform the given operation on.
    - workloadHierarchy - WorkloadLevelHierarchy: Provide optional workload hierarchy for RBAC and SLA, none value is assumed to be All workload hierarchy.
    - gcpNativeProtectionFeatures - list of GcpNativeProtectionFeatures: List of GCP native protection features.
- Returns GcpNativeProjectConnection.
### root
Returns the top-level object for GCP workloads in Rubrik, from which projects and their
workloads can be listed.

- The root subcommand takes no arguments.
- Returns GcpNativeRoot.
### storeddisklocations
Lists the distinct regions and zones of the GCP disks Rubrik has discovered.

- There is a single argument of type System.String.
- Returns ListStoredDiskLocationsReply.
