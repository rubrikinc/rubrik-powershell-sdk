# New-RscQueryFileset
## Subcommands
### linux
Returns the details of a Linux fileset.

- There is a single argument of type System.String.
- Returns LinuxFileset.
### requeststatus
Returns the status, progress, and any error of an asynchronous fileset request, such as an on-demand backup, download, export, or restore.

- There is a single argument of type GetFilesetAsyncRequestStatusInput.
- Returns AsyncRequestStatus.
### share
Returns the details of a NAS share fileset.

- There is a single argument of type System.String.
- Returns ShareFileset.
### template
Returns the details of a fileset template.

- There is a single argument of type System.String.
- Returns FilesetTemplate.
### templates
Lists the fileset templates under a host root: Linux, Windows, NAS, or Exchange.

- There are 8 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortBy - HierarchySortByField: Field to sort by; results are sorted only when sortOrder is also set.
    - sortOrder - SortOrder: Sorts the order of results.
    - filter - list of Filters: Filters the results by object fields. Supported fields: NAME, NAME_EXACT_MATCH, NAME_PREFIX, IS_RELIC, IS_GHOST, IS_ARCHIVED, CLUSTER_ID, IS_REPLICATED, and FILESET_TEMPLATE_OS_TYPE (UnixLike, Linux, Windows, ANY, or NONE). Ghost objects and hidden replicas are excluded unless IS_GHOST or IS_REPLICATED is set.
    - hostRoot - HostRoot: LINUX_HOST_ROOT, WINDOWS_HOST_ROOT, NAS_HOST_ROOT, or EXCHANGE_ROOT.
- Returns FilesetTemplateConnection.
### templatesbyfids
Returns the fileset templates with the given IDs that the caller can view.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - fids - list of System.Strings: Rubrik IDs of the fileset templates to return.
    - sortBy - HierarchySortByField: Field to sort by; results are sorted only when sortOrder is also set.
    - sortOrder - SortOrder: Sort direction; applies only when sortBy is also set.
- Returns FilesetTemplateConnection.
### windows
Returns the details of a Windows fileset.

- There is a single argument of type System.String.
- Returns WindowsFileset.
