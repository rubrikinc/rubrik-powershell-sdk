### OktaUserIdFilterVariant
Type of filter variant.

- directFilter: OktaUserDirectIdFilter
  - Direct association filters (no inclusion rule needed).
- policyFilter: OktaUserPolicyIdFilter
  - Policy-based filters (inclusion rule required).
- authServerPolicyRuleIdFilter: OktaUserAuthServerPolicyRuleIdFilter
  - Filter by Okta authorization server policy rule ID.
- groupRuleIdFilter: OktaUserGroupRuleIdFilter
  - Filter to users excluded by a specific group rule
(`conditions.people.users.exclude`).
