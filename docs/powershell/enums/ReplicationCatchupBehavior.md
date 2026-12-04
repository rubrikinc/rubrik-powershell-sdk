### ReplicationCatchupBehavior
Behavior of replication catch-up for a replication target.

- REPLICATION_CATCHUP_BEHAVIOR_UNSPECIFIED - Behavior is not set. The cluster configuration applies.
- PRIORITIZE_RECENT_SNAPSHOTS - Replicate the most recent snapshots first.
- REPLICATE_ALL_IN_ORDER - Replicate all snapshots in the catch-up window in the order they were taken.
