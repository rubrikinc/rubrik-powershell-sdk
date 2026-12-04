### ReplicationSpecV2
Replication specification.

- retentionDuration: Duration
  - Retention duration.
- replicationLocalRetentionDuration: Duration
  - Time snapshot is kept on local target cluster.
- cascadingArchivalSpecs: list of CascadingArchivalSpecs
  - Cascading Archival Specifications.
- replicationPairs: list of SlaReplicationPairs
  - Datacenter replication pairs.
- awsRegion: System.String
  - AWS region.
- azureRegion: System.String
  - Azure Region.
- databaseLogRetentionInfo: DatabaseLogRetentionInfoType
  - Per-workload database transaction log retention policy for this location.
- catchupWindowInDays: System.Int32
  - Number of days of local history, counted back from now, that are eligible for replication to this target.
Zero means unset: the cluster configuration applies. Set together with catchup_behavior.
- catchupBehavior: ReplicationCatchupBehavior
  - How the cluster replicates the snapshots inside the catch-up window.
UNSPECIFIED means unset: the cluster configuration applies. Set together with catchup_window_in_days.
- awsTarget: AwsReplicationTarget
  - AWS location used as the replication target.
- azureTarget: AzureReplicationTarget
  - Azure location used as the replication target.
- cluster: SlaReplicationCluster
  - Rubrik cluster used as the replication target.
- targetMapping: TargetMapping
  - Replication target mapping.
