### PromoteHostForestRestoreJobStatus
Status of the promote host forest restore job.

- lastUpdatedAt: DateTime
  - Timestamp of the most recent job status update.
- status: ActiveDirectoryForestRestoreStatus
  - Status of the promote host forest restore job.
- retryStatus: list of JobRetryStatuss
  - Status from each retry attempt of the promote host job.
- failureAcknowledgedSteps: list of FailureAcknowledgedSteps
  - Steps whose failures have been acknowledged by the user.
- snapshotId: System.String
  - ID of the IFM snapshot the host is promoted from. Matches the snapshot_id
of an entry in snapshot_download_statuses when the snapshot is downloaded
from an archival location. Empty when the host is promoted without IFM.
- host: PhysicalHost
  - Summary of the host being promoted.
- domain: ActiveDirectoryDomain
  - Summary of the domain where the host is being promoted to.
