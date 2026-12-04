### AdForestRestorePromoteHostJobStatus
AdForestRestorePromoteHostJobStatus is the per-host promotion status for a
post-forest-restore child job, with host and domain resolved as named objects.

- host: AdHostInfo
  - Host being promoted.
- lastUpdatedAt: DateTime
  - Time this host-promotion status was last updated.
- status: ActiveDirectoryForestRestoreStatus
  - Recovery status of the host-promotion job.
- domain: AdDomainInfo
  - Domain the host is promoted into.
- retryStatus: list of JobRetryStatuss
  - Status from each retry attempt of the promote host job.
- failureAcknowledgedSteps: list of FailureAcknowledgedSteps
  - Steps whose failures have been acknowledged by the user.
- snapshotId: System.String
  - ID of the IFM snapshot the host is promoted from. Matches the snapshot_id
of an entry in snapshot_download_statuses of the child job when the
snapshot is downloaded from an archival location. Empty when the host is
promoted without IFM.
