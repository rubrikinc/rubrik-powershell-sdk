### OpenstackProxyVmPolicyValidationReportOverallStatus
Rolled-up verdict of all pre-flight checks of a proxy virtual machine policy; only a failure blocks a change.

- OPENSTACK_PROXY_VM_POLICY_VALIDATION_REPORT_OVERALL_STATUS_PASS - Every check passed.
- OPENSTACK_PROXY_VM_POLICY_VALIDATION_REPORT_OVERALL_STATUS_WARNING - Every check completed and none failed, but at least one warned.
- OPENSTACK_PROXY_VM_POLICY_VALIDATION_REPORT_OVERALL_STATUS_FAIL - At least one check failed, which blocks the change.
- OPENSTACK_PROXY_VM_POLICY_VALIDATION_REPORT_OVERALL_STATUS_COULD_NOT_VALIDATE - No check failed, and at least one could not be completed because the OpenStack cloud could not be asked.
