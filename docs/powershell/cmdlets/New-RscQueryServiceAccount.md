# New-RscQueryServiceAccount
## Subcommands
### isorgdisabled
Returns true when service accounts are turned off for the caller's organization, in which case
updateServiceAccount and rotateServiceAccountSecret fail.

- The isorgdisabled subcommand takes no arguments.
- Returns System.Boolean.
### serviceaccount
Lists the service accounts in the caller's organization that the caller can see, with the roles assigned
directly to each account.

- There are 8 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortOrder - SortOrder: Sorts the order of results.
    - sortBy - ServiceAccountSortBy: Service account argument to sort by.
    - searchText - System.String: Search for a service account.
    - roleIds - list of System.Strings: Assigned role IDs for service account.
- Returns ServiceAccountConnection.
