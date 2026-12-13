### OktaGroupIdFilterVariant
Type of filter variant.

- directFilter: OktaGroupDirectIdFilter
  - Direct association filters (no inclusion rule needed).
- policyFilter: OktaGroupPolicyIdFilter
  - Policy-based filters (inclusion rule required).
- authServerPolicyRuleIdFilter: OktaGroupAuthServerPolicyRuleIdFilter
  - Filter by Okta authorization server policy rule ID.
- groupRuleIdFilter: OktaGroupGroupRuleIdFilter
  - Filter to groups assigned (targeted) by a specific group rule
(`actions.assignUserToGroups.groupIds`).
