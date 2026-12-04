# New-RscQueryNas
## Subcommands
### clouddirectnasshares
Paginated list of NAS Cloud Direct shares.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortBy - HierarchySortByField: Sort hierarchy objects according to the hierarchy field.
    - sortOrder - SortOrder: Sorts the order of results.
    - filter - list of Filters: Hierarchy object filter.
- Returns CloudDirectNasShareConnection.
### clouddirectnassystem
NAS Cloud Direct system.

- There is a single argument of type System.String.
- Returns CloudDirectNasSystem.
### clouddirectnassystems
Paginated list of NAS Cloud Direct systems.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortBy - HierarchySortByField: Sort hierarchy objects according to the hierarchy field.
    - sortOrder - SortOrder: Sorts the order of results.
    - filter - list of Filters: Hierarchy object filter.
- Returns CloudDirectNasSystemConnection.
### fileset
Returns one NAS fileset, a protected set of files on a NAS share, by its ID.

- There is a single argument of type System.String.
- Returns NasFileset.
### namespace
Returns one NAS namespace, a grouping of volumes and shares on a NAS system, by its ID.

- There is a single argument of type System.String.
- Returns NasNamespace.
### namespaces
Paginated list of NAS Namespaces.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortBy - HierarchySortByField: Field to sort the results by.
    - sortOrder - SortOrder: Sorts the order of results.
    - filter - list of Filters: Conditions that narrow the results. Supported fields are name, relic state, ghost
state, the parent NAS system's vendor type and the parent NAS system's name.
- Returns NasNamespaceConnection.
### share
Returns one NAS share, an NFS export or SMB share, by its ID.

- There is a single argument of type System.String.
- Returns NasShare.
### shares
Paginated list of NAS Shares.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortBy - HierarchySortByField: Field to sort the results by.
    - sortOrder - SortOrder: Sorts the order of results.
    - filter - list of Filters: Conditions that narrow the results. Supported fields are name, relic state, ghost
state, share type, hidden state, stale state, the parent NAS system's name and vendor type.
- Returns NasShareConnection.
### system
Returns one registered NAS system, such as a NetApp or Isilon cluster, by its ID.

- There is a single argument of type System.String.
- Returns NasSystem.
### systems
Paginated list of NAS Systems.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortBy - HierarchySortByField: Field to sort the results by.
    - sortOrder - SortOrder: Sorts the order of results.
    - filter - list of Filters: Conditions that narrow the results. Supported fields are name, relic state, ghost
state and NAS vendor type.
- Returns NasSystemConnection.
### topleveldescendants
Lists the highest-level NAS objects the caller can access: NAS systems, namespaces, volumes, shares,
filesets, or SnapMirror Cloud workloads.

- There are 8 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortBy - HierarchySortByField: Field to sort the results by.
    - sortOrder - SortOrder: Sorts the order of results.
    - typeFilter - list of HierarchyObjectTypeEnums: Object types to include, from the six above.
    - filter - list of Filters: Conditions that narrow the results. Supported fields are name, relic state and ghost
state.
- Returns CdmHierarchyObjectConnection.
### volume
Returns one NAS volume on a NAS system by its ID.

- There is a single argument of type System.String.
- Returns NasVolume.
