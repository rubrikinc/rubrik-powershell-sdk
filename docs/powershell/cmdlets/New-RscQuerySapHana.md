# New-RscQuerySapHana
## Subcommands
### database
Returns one SAP HANA database by its Rubrik ID; find IDs with sapHanaDatabases.

- There is a single argument of type System.String.
- Returns SapHanaDatabase.
### databases
Connection of filtered SAP HANA databases based on specific filters.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortBy - HierarchySortByField: Field to sort the SAP HANA databases by.
    - sortOrder - SortOrder: Sorts the order of results.
    - filter - list of Filters: Field-and-value filters applied to the list.
- Returns SapHanaDatabaseConnection.
### logsnapshot
Returns one SAP HANA log snapshot by its Rubrik ID; find IDs with sapHanaLogSnapshots.

- There is a single argument of type System.String.
- Returns SapHanaLogSnapshot.
### logsnapshots
Connection of all log snapshots for SAP HANA.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortOrder - SortOrder: Sorts the order of results.
    - sortBy - SapHanaLogSnapshotSortBy: Field to sort SAP HANA log snapshots.
    - filter - SapHanaLogSnapshotFilterInput: Field to filter SAP HANA log snapshots.
- Returns SapHanaLogSnapshotConnection.
### recoverablerange
Returns one SAP HANA recoverable range, a span of time a database can be recovered to, by its Rubrik ID; find IDs with sapHanaRecoverableRanges.

- There is a single argument of type System.String.
- Returns SapHanaRecoverableRange.
### recoverableranges
Connection of all recoverable ranges for SAP HANA.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortOrder - SortOrder: Sorts the order of results.
    - sortBy - SapHanaRecoverableRangeSortBy: Field to sort SAP HANA recoverable ranges.
    - filter - SapHanaRecoverableRangeFilterInput: Field to filter SAP HANA recoverable ranges.
- Returns SapHanaRecoverableRangeConnection.
### system
Returns one SAP HANA system by its Rubrik ID; find IDs with sapHanaSystems.

- There is a single argument of type System.String.
- Returns SapHanaSystem.
### systems
Connection of filtered SAP HANA systems based on specific filters.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortBy - HierarchySortByField: Field to sort the SAP HANA systems by.
    - sortOrder - SortOrder: Sorts the order of results.
    - filter - list of Filters: Field-and-value filters applied to the list.
- Returns SapHanaSystemConnection.
