### OpenstackProxyVmPolicy
Named proxy virtual machine scheduling policy of an OpenStack environment, which sets how proxy virtual machines boot, where they are deployed, how they are sized, what happens to them after an operation, how many are kept warm and whether they are shared across job types.

- id: System.String
  - Required. The ID of the proxy virtual machine policy.
- name: System.String
  - Required. The name of the policy. Unique within an OpenStack environment.
- postOperationAction: OpenstackProxyVmPolicyPostOperationAction
  - What happens to a proxy virtual machine once the operation that used it finishes. When unset, each call site keeps its existing behavior rather than adopting a single action.
- volumeTypeId: System.String
  - The Cinder volume type for the proxy virtual machine's boot volume. Applies only when bootMethod is CINDER_VOLUME. When unset, the default volume type of the Cinder service is used.
- openstackEnvironmentId: System.String
  - Required. The ID of the OpenStack environment that owns this policy.
- standbyCount: System.Int32
  - Number of proxy virtual machines to keep warm and ready. When unset or zero, no proxy virtual machines are pre-provisioned.
- deploymentProjectMode: OpenstackProxyVmPolicyDeploymentProjectMode
  - Whether proxy virtual machines are deployed into a dedicated backup project or into the workload's own project. When unset, the built-in default applies.
- isSharedAcrossJobTypes: System.Boolean
  - Whether a proxy virtual machine deployed under this policy may be reused by a different kind of job. When unset, the built-in default applies.
- governedVmCount: System.Int32
  - The number of virtual machines governed by this policy. Returned by the list and get operations and computed per request. Ignored on write.
- flavorId: System.String
  - The flavor to size proxy virtual machines with. When unset, the built-in default applies.
- validation: OpenstackProxyVmPolicyValidationReport
  - The pre-flight validation of the policy against the OpenStack cloud. Returned only by the create and update operations. A write is refused when any check fails; warnings and checks that could not run are reported here and do not block the write.
- bootMethod: OpenstackProxyVmPolicyBootMethod
  - How proxy virtual machines boot. When unset, the built-in default applies, which is to boot from a Cinder volume.
- deploymentProjectId: System.String
  - The project to deploy proxy virtual machines into. Required when deploymentProjectMode is DEDICATED_BACKUP_PROJECT, and ignored otherwise.
