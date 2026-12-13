### TakeOnDemandSaasSnapshotReply
Result of starting on-demand snapshots of SaaS app workloads.

- jobInfos: list of SaasAsyncJobInfos
  - Job information for each snapshot that was started.
- errors: list of SaasAsyncJobErrors
  - List of errors for the workloads for which the on-demand snapshot could
not be triggered.
