### OpenstackDeploymentProjectStandbyTotal
Number of standby proxy virtual machines a deployment project would hold, and which projects and policies ask for them.

- contributingPolicyIds: list of System.Strings
  - Required. The policies that supply those standby counts.
- standbyTotal: System.Int32
  - Required. The effective number of standby proxy virtual machines requested for this deployment project.
- contributingProjectIds: list of System.Strings
  - Required. The workload projects whose effective policy asks for standby proxy virtual machines here.
- deploymentProjectId: System.String
  - Required. The project that standby proxy virtual machines are deployed into.
