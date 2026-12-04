### ForestRestoreJobStatus
Status of the forest restore job.

- id: System.String
  - The ID of the taskchain.
- domainControllers: list of DomainControllerForestRestoreJobStatuss
  - Status of the restore job for the individual domain controller.
- promoteHosts: list of PromoteHostForestRestoreJobStatuss
  - Status of the promote host job for the individual domain.
- jobPhase: ForestRestoreJobPhase
  - Current phase of the forest restore job.
- forestName: System.String
  - Name of the forest being recovered (root domain FQDN).
- finalRecoveryStatus: System.String
  - Terminal recovery status. Empty for in-progress recoveries.
- recoveryPointInTime: DateTime
  - Operator's chosen recovery point-in-time for the forest recovery.
- snapshotDownloadStatuses: list of SnapshotDownloadStatuss
  - Status of each snapshot download from an archival location. Domain
controllers and hosts reference an entry through their snapshot_id.
- taskchainInfo: TaskchainInfoReply
  - Taskchain of the forest restore job.
- adHocTaskchainInfo: TaskchainInfoReply
  - Taskchain info for the latest ad-hoc job. Null if no ad-hoc job has been triggered.
