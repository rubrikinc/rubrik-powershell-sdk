### DomainControllerForestRestoreJobStatus
Status of the domain controller forest restore job.

- lastUpdatedAt: DateTime
  - Timestamp of the most recent job status update.
- status: ActiveDirectoryForestRestoreStatus
  - Status of the domain controller forest restore job.
- isBmr: System.Boolean
  - Whether the recovery type is BMR.
- isAlternateHost: System.Boolean
  - Whether the recovery is happening on an alternate host.
- retryStatus: list of JobRetryStatuss
  - Status from each retry attempt of the forest restore job.
- failureAcknowledgedSteps: list of FailureAcknowledgedSteps
  - Steps whose failures have been acknowledged by the user.
- recoveryMethod: RecoveryMethod
  - Recovery method for the domain controller.
- snapshotId: System.String
  - ID of the snapshot the domain controller is recovered from. Matches the
snapshot_id of an entry in snapshot_download_statuses when the snapshot is
downloaded from an archival location. Empty on legacy records.
- domainController: ActiveDirectoryDomainController
  - Summary of the given Active Directory domain controller.
- recoveryTargetDcId: System.String
  - FID of the domain controller on the cluster where the recovery ran.
