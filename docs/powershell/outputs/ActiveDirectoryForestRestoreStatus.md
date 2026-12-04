### ActiveDirectoryForestRestoreStatus
Status of the domain controller forest restore job.

- statusMessage: System.String
  - Supported in v9.2+
Detailed information related to the status at the domain controller level.
- restoreInfo: ActiveDirectoryForestRestoreInfo
  - Optional data the job reports about what it restored. Intended for use by Rubrik; not meant for direct use.
- dcStatus: ForestRecoveryDcStatus
  - Required. Supported in v9.2+
Current status at the domain controller level.
- phase: ForestRecoveryJobPhase
  - Required. Supported in v9.2+
Current phase of the job.
- steps: list of ActiveDirectoryForestRestoreStepProgresss
  - Required. Supported in v9.2+
List of steps in the job.
- status: AsyncRequestStatus
  - Required. Supported in v9.2+
Status of the job.
