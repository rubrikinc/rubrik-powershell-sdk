### OktaPolicyRule
Policy rule information.

- id: System.String
  - The policy rule's ID.
- name: System.String
  - The policy rule's name.
- status: OktaPolicyRuleStatus
  - The policy rule's status.
- priority: System.Int32
  - The policy rule's priority.
- excludedUsersCount: System.Int32
  - The number of excluded users for this policy rule.
- lastUpdatedDate: DateTime
  - The last updated date of the policy rule.
- includedUserCount: System.Int32
  - The number of included users for this policy rule.
- includedGroupCount: System.Int32
  - The number of included groups for this policy rule.
- excludedGroupCount: System.Int32
  - The number of excluded groups for this policy rule.
- includedNetworkZoneCount: System.Int32
  - The number of included network zones for this policy rule.
- excludedNetworkZoneCount: System.Int32
  - The number of excluded network zones for this policy rule.
- includedAppCount: System.Int32
  - The number of included apps for this policy rule.
- excludedAppCount: System.Int32
  - The number of excluded apps for this policy rule.
- identityProviderCount: System.Int32
  - The number of identity providers included in this policy rule.
- authenticatorsCount: System.Int32
  - The number of authenticators this policy rule references.
- behaviorDetectionsCount: System.Int32
  - The number of behavior detections this policy rule references, including
ones that exist only as a name in the rule and are missing from the
snapshot. Unset when the rule's type cannot reference a behavior detection.
- deviceAssurancePoliciesCount: System.Int32
  - The number of device assurance policies this policy rule links. Zero when
the rule links none, including a rule whose type cannot link one.
