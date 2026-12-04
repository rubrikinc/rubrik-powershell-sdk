### OpenstackProxyVmPolicyValidationFinding
Result of one pre-flight check of a proxy virtual machine policy.

- attribute: OpenstackProxyVmPolicyValidationFindingAttribute
  - Required. What the check examined.
- message: System.String
  - Required. Reason the check reached its verdict, and how to fix a failure.
- status: OpenstackProxyVmPolicyValidationFindingStatus
  - Required. The verdict. COULD_NOT_VALIDATE means that the OpenStack cloud could not be asked, not that the answer was no.
- deploymentProjectId: System.String
  - The deployment project the check examined. Absent for checks that apply to the whole environment.
