### K8sPostgresDbClusterAppMetadata
K8s PostgreSQL DB cluster workload related app metadata for a snapshot.

- stats: KosmosDataSnapshotStats
  - The statistics of the K8s PostgreSQL DB cluster snapshot.
- snapshotType: K8sPostgresSnapshotType
  - Type of the K8s PostgreSQL data snapshot. Unspecified when CDM did not
stamp a backup type on the snapshot.
