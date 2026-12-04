### PromoteHostPostForestRestoreInput
Request parameters for promoting additional hosts into an already-recovered
Active Directory forest.

- parentForestRestoreTaskchainId: System.String
  - Identifier of the parent forest recovery job.
- domainPromotionConfigs: list of DomainPromotionInputs
  - Domains into which hosts are promoted, with their host configs.
- downloadConfigs: list of SnapshotDownloadInputs
  - Snapshots to download from an archival location before promotion. Each
snapshot_id must be the ifm_snapshot_id of a host in this request, and
must appear at most once.
