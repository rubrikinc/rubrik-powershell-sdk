### TakeOnDemandSaasSnapshotInput
Input for taking on-demand snapshots of SaaS app workloads.

- workloadIds: list of System.Strings
  - RSC IDs of the workloads to take on-demand snapshots of.
- saasAppType: SaasApplicationType
  - SaaS app type of the specified workloads.
- slaId: System.String
  - ID of the SLA Domain whose retention the on-demand snapshot follows.
Accepts an SLA Domain ID or "DoNotProtect" to retain the snapshot forever.
When empty, the snapshot follows the workload's assigned SLA Domain.
Supported for OKTA, SAAS_AZURE_DEVOPS, SAAS_GITHUB and SAAS_GITHUB_ORG.
