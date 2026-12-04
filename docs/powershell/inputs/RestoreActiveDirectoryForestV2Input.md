### RestoreActiveDirectoryForestV2Input
RestoreActiveDirectoryForestV2Req is the request for initiating
an Active Directory Forest Restore job with streamlined input.

- forestConfig: ForestRecoveryGlobalConfig
  - Forest-level recovery configuration.
- domainConfigs: list of DomainRecoveryInputs
  - List of per-domain recovery configurations.
Each domain contains its DCs to recover and hosts to promote.
- downloadConfigs: list of SnapshotDownloadInputs
  - Snapshots to download from an archival location before recovery. Each
snapshot_id must be the snapshot_id of a DC or the ifm_snapshot_id of a
host in this request, and must appear at most once.
