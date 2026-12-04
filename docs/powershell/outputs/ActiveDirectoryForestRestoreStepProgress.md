### ActiveDirectoryForestRestoreStepProgress
Status of the step in the domain controller forest restore job.

- statusMessage: System.String
  - Supported in v9.2+
Detailed information related to the status of the step.
- isSubStep: System.Boolean
  - Supported in v9.3+
Whether the step is a sub-step.
- parentStep: ForestRecoveryStep
  - Supported in v9.3+
Parent step of the sub-step.
- startTime: DateTime
  - Supported in v9.2+
The start time of the step.
- endTime: DateTime
  - Supported in v9.2+
The end time of the step.
- progressPercentage: System.Single
  - Required. Supported in v9.2+
Progress of the step in percentage.
- shouldIgnoreFailure: System.Boolean
  - Required. Supported in v9.2+
Whether to ignore step's failure.
- status: ForestRecoveryStepStatus
  - Required. Supported in v9.2+
Status of the step.
- forestRecoveryStep: ForestRecoveryStep
  - Required. Supported in v9.2+
Forest recovery step.
