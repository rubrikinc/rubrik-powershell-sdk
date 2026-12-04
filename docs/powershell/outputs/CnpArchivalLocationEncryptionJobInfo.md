### CnpArchivalLocationEncryptionJobInfo
Status of a single key-management operation for an archival location. An unset
message means the operation has not run for the location. The fields form a
per-operation row of the location's key-hierarchy operation state.

- status: CnpArchivalLocationEncryptionJobStatus
  - Current status of the operation.
- requestedTime: DateTime
  - Time the current operation cycle started.
- lastSuccessfulAt: DateTime
  - Time the operation most recently succeeded; unset if it has never succeeded.
- errorMessage: System.String
  - Human-readable reason for the most recent failure; empty when not failed.
