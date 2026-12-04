### OpenstackProxyVmPolicyValidationReport
Pre-flight validation of a proxy virtual machine policy against the OpenStack cloud, with a verdict and a reason for each check.

- findings: list of OpenstackProxyVmPolicyValidationFindings
  - Required. The result of every check that ran, with the reason for each.
- overallStatus: OpenstackProxyVmPolicyValidationReportOverallStatus
  - Required. The rolled-up status. FAIL when any check failed, otherwise COULD_NOT_VALIDATE when any check could not run, otherwise WARNING when any check warned, otherwise PASS. Only FAIL blocks a write.
- standbyTotals: list of OpenstackDeploymentProjectStandbyTotals
  - Required. The effective number of standby proxy virtual machines that each deployment project would hold after the write, and which projects and policies ask for them.
