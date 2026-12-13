### OktaUserPolicyIdFilter
Policy-based ID filter for Users (POLICY_ID, POLICY_RULE_ID).

- type: OktaUserPolicyIdFilterType
  - The type of policy ID filter.
- values: list of System.Strings
  - The ID values to filter by (OR relationship between values).
- inclusionRule: OktaUserFilterInclusionRule
  - Inclusion rule for the filter (REQUIRED for policy-based filters).
