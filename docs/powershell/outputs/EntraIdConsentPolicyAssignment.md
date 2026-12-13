### EntraIdConsentPolicyAssignment
A consent policy assignment links an app consent policy to a tenant consent setting or a custom role.

- id: System.String
  - Identifier of the consent policy assignment.
- policyId: System.String
  - Identifier of the assigned app consent policy.
- policyName: System.String
  - Display name of the assigned app consent policy. It is empty if the policy cannot be found.
- kind: EntraIdConsentActionKind
  - Consent action allowed by the assignment.
