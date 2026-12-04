### ActiveDirectoryComparisonSnapshotInfo
Information and preparation status for one snapshot in a comparison job.

- snapshot: ActiveDirectorySnapshotInfo
  - Snapshot details.
- downloadStatus: AsyncRequestStatus
  - Asynchronous CDM snapshot download request status (if archived/cold).
- onDemandStatus: AsyncRequestStatus
  - Asynchronous CDM on-demand snapshot creation request status (if taken on-demand).
