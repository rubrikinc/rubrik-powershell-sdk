### ReplicationSpecV2Input
Replication specification.

- clusterUuid: System.String
  - Cluster UUID.
- storageSettingId: System.String
  - Storage setting ID.
- retentionDuration: SlaDurationInput
  - Retention duration.
- awsAccount: System.String
  - AWS account.
- azureSubscription: System.String
  - Azure subscription.
- replicationLocalRetentionDuration: SlaDurationInput
  - Time snapshot is kept on local target cluster.
- cascadingArchivalSpecs: list of CascadingArchivalSpecInputs
  - Cascading Archival Specifications.
- replicationPairs: list of ReplicationPairInputs
  - Datacenter replication pairs.
- awsRegion: AwsNativeRegionForReplication
  - AWS region.
- azureRegion: AzureNativeRegionForReplication
  - Azure region.
- databaseLogRetentionInfo: DatabaseLogRetentionInfo
  - Optional per-workload database transaction log retention policy for this replication location.
- targetMappingId: System.String
  - ID of the target mapping used as the replication target.
- catchupWindowInDays: System.Int32
  - Number of days of local history, counted back from now, that are eligible for replication to this target.
Zero means unset: the cluster configuration applies. Set together with catchup_behavior.
- catchupBehavior: ReplicationCatchupBehavior
  - How the cluster replicates the snapshots inside the catch-up window.
UNSPECIFIED means unset: the cluster configuration applies. Set together with catchup_window_in_days.
