### OktaAuthServerPolicyRule
Represents an Okta Auth Server Policy Rule backed up from a tenant snapshot.

- id: System.String
  - The rule's ID.
- name: System.String
  - The rule's name.
- status: OktaAuthServerPolicyRuleStatus
  - The rule's status.
- priority: System.Int32
  - The rule's evaluation priority.
- grantTypes: list of OktaAuthServerGrantTypes
  - OAuth grant types allowed by this rule.
- usersCount: System.Int32
  - Number of users included by this rule.
- groupsCount: System.Int32
  - Number of groups included by this rule.
- scopesCount: System.Int32
  - Number of scopes included by this rule.
