### OktaIdpRoutingRule
Represents an IdP Discovery Policy routing rule that references a
specific IdP. Sourced from policy-rule rows whose IdpsInclude array
contains the target IdP ID.

- id: System.String
  - Policy rule ID (UUID).
- name: System.String
  - Policy rule name.
- status: OktaIdpRoutingRuleStatus
  - Lifecycle status.
- priority: System.Int32
  - Rule priority (1-based, lower = higher priority).
- includedAppsCount: System.Int32
  - Number of applications included in this routing rule.
