# New-RscQueryReplication
## Subcommands
### incomingstats
Get a time series of total incoming bandwidth to the replication clusters.

- There is a single argument of type ReplicationBandwidthIncomingInput.
- Returns InternalReplicationBandwidthIncomingResponse.
### networkthrottlebypass
Retrieves replication throttle bypass status for all the targets of a replication source.

- There is a single argument of type QueryReplicationTargetInfoInput.
- Returns ReplicationTargetThrottleBypassSummaryListResponse.
### networkthrottlebypassbyid
Retrieves replication throttle bypass status for a specified replication target and source.

- There is a single argument of type QueryByIdReplicationTargetInfoInput.
- Returns ReplicationNetworkThrottleBypassReply.
### outgoingstats
Get the time series of total outgoing bandwidth from the replication clusters.

- There is a single argument of type ReplicationBandwidthOutgoingInput.
- Returns InternalReplicationBandwidthOutgoingResponse.
### pairs
Lists replication pairs, each a source Rubrik cluster and the target cluster it replicates to.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortBy - ReplicationPairsQuerySortByField: Field to sort by for replication pairs.
    - sortOrder - SortOrder: Sort order.
    - filter - ReplicationPairsQueryFilter: Filter for replication pairs query.
- Returns ReplicationPairConnection.
### validsources
Lists Rubrik clusters that can be chosen as replication sources, local or cross-account.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortBy - ListValidReplicationSourcesSortByField: Field to sort by for valid replication sources.
    - sortOrder - SortOrder: Sort order.
    - isCrossAccount - System.Boolean: Specification for Rubrik clusters to be retrieved - local or cross-account.
- Returns ValidReplicationSourceConnection.
### validtargets
Lists Rubrik clusters that can be chosen as replication targets.

- There are 8 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortBy - ListValidReplicationTargetsSortByField: Field to sort by for valid replication targets.
    - sortOrder - SortOrder: Sort order.
    - isCrossAccount - System.Boolean: Deprecated; use validReplicationTargetFilter instead.
    - validReplicationTargetFilter - ListValidReplicationTargetFilter: Filter to retrieve valid replication targets.
- Returns ValidReplicationTargetConnection.
