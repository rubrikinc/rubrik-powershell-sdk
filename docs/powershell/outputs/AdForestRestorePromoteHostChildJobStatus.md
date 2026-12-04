### AdForestRestorePromoteHostChildJobStatus
AdForestRestorePromoteHostChildJobStatus is the status of a single standalone host-promotion
child job parented to a forest-restore taskchain.

- taskchainUuid: System.String
  - Taskchain UUID of the child host-promotion job.
- phase: ForestRestoreJobPhase
  - Current phase of the child host-promotion job.
- finalRecoveryStatus: System.String
  - Terminal recovery status. Empty for in-progress child jobs.
- promoteHostsStatus: list of AdForestRestorePromoteHostJobStatuss
  - Per-host promotion statuses for this child job.
- taskchainInfo: TaskchainInfoReply
  - Taskchain info for this child job itself. For completed jobs whose live
record has been purged, this is reconstructed from stored metadata.
- adHocTaskchainInfo: TaskchainInfoReply
  - Taskchain info for the latest ad-hoc job. Unset if no ad-hoc job has been
triggered or if the record is no longer available.
- snapshotDownloadStatuses: list of SnapshotDownloadStatuss
  - Status of each snapshot download from an archival location for this child
job. Hosts reference an entry through their snapshot_id.
