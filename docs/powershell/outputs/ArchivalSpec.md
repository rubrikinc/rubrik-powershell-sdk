### ArchivalSpec
Archiving specification.

- threshold: System.Int32
  - Archival threshold.
- thresholdUnit: RetentionUnit
  - Unit of archival threshold.
- archivalTieringSpec: ArchivalTieringSpec
  - Archival tiering specification.
- frequencies: list of RetentionUnits
  - Archives all snapshots taken with the specified frequency.
- archivalLocationToClusterMapping: list of ArchivalLocationToClusterMappings
  - Mapping between the archival location and the Rubrik cluster.
- isComplianceImmutabilityEnabled: System.Boolean
  - Specifies whether compliance immutability, a fixed immutability lock for the retention period, is enabled for snapshot archiving to this location. It can be enabled for Compliance Retention Lock SLA Domains.
- storageSetting: TargetMapping
  - Storage settings of an archival group. Always populated.
- archivalGroup: TargetMapping
  - Archival storage settings of an archival group. Same data as storage_setting, but set only when the sla-populate-archival-group-v2 account setting is enabled; otherwise null.
- databaseLogRetentionInfo: DatabaseLogRetentionInfoType
  - Per-workload database transaction log retention policy for this location.
