### AcknowledgeActiveDirectoryForestRestoreFailedHealthChecksInput
Input for acknowledging failed health checks in Active Directory forest restore.

- taskchainUuid: System.String
  - UUID of the taskchain for the forest restore job.
- promoteHosts: list of AcknowledgeAdPromoteHostHealthCheckStepInputs
  - List of promote host health check steps to acknowledge.
- forestRestores: list of AcknowledgeAdForestRestoreHealthCheckStepInputs
  - List of forest restore health check steps to acknowledge.
