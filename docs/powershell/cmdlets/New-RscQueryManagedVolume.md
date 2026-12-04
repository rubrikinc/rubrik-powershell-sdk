# New-RscQueryManagedVolume
## Subcommands
### inventorystats
Returns the count, provisioned size, and used size (in bytes) of Managed Volumes, split into always-mounted and SLA-based Managed Volumes.

- The inventorystats subcommand takes no arguments.
- Returns ManagedVolumeInventoryStats.
### livemounts
Lists Live Mounts of Managed Volume snapshots, one page at a time.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortBy - HierarchySortByField: Field to sort the results by.
    - sortOrder - SortOrder: Sorts the order of results.
    - filter - list of Filters: Filters the results.
- Returns ManagedVolumeMountConnection.
### managedvolume
Returns one Managed Volume by its ID.

- There is a single argument of type System.String.
- Returns ManagedVolume.
### managedvolumes
Lists Managed Volumes, one page at a time.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortBy - HierarchySortByField: Field to sort the results by.
    - sortOrder - SortOrder: Sorts the order of results.
    - filter - list of Filters: Filters the results.
- Returns ManagedVolumeConnection.
