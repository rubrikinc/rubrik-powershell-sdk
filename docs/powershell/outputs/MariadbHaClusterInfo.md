### MariadbHaClusterInfo
HA cluster configuration and replica topology for a MariaDB instance.

- activeReplicaId: System.String
  - ID of the replica currently elected as the backup source. Null when it cannot be determined.
- replicas: list of MariadbTopologyReplicaInfos
  - Topology replicas in this HA cluster. Might be empty prior to the first discovery run.
- backupNodePreference: MariadbBackupNodePreference
  - Customer-configured preference for which replica acts as the backup source. Null when not set, or when the strategy is not recognized by this version of Rubrik Security Cloud (version skew).
