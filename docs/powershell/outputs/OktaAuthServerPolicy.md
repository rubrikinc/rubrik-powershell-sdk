### OktaAuthServerPolicy
Represents an Okta Auth Server Access Policy backed up from a tenant
snapshot.

- id: System.String
  - The policy's ID.
- name: System.String
  - The policy's name.
- description: System.String
  - The policy's description.
- status: OktaAuthServerPolicyStatus
  - The policy's status.
- priority: System.Int32
  - The policy's evaluation priority (lower = higher).
- applicationCount: System.Int32
  - Number of applications mapped to this policy
(size of conditions.clients.include).
- policyRulesCount: System.Int32
  - Number of rules under this policy.
- isPolicyAssignedToAllApplications: System.Boolean
  - True when the policy is assigned to all OAuth clients
(apps_include == {"ALL_CLIENTS"}). The UI surfaces this directly
because application_count alone is ambiguous in that case (it would
be reported as 1 since the sentinel itself occupies a slot).
