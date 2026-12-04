### ActiveDirectorySnapshotComparisonJob
One snapshot comparison job record.

- sessionId: System.Int64
  - Identifier of the comparison session this job produced.
- dcId: System.String
  - Unique identifier of the domain controller both snapshots belong to.
- startTime: DateTime
  - Time the comparison job started.
- sourceSnapshot: ActiveDirectoryComparisonSnapshotInfo
  - Source snapshot details and preparation status.
- targetSnapshot: ActiveDirectoryComparisonSnapshotInfo
  - Target snapshot details and preparation status.
- status: TaskchainState
  - Execution status of the comparison taskchain.
- taskChainInfo: TaskchainInfoReply
  - Job tracking details for the comparison job.
- phase: ActiveDirectorySnapshotComparisonPhase
  - Current execution phase of the snapshot comparison job.
