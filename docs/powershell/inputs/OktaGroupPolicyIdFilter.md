### OktaGroupPolicyIdFilter
Policy-based ID filter for Groups (POLICY_ID, POLICY_RULE_ID).

- type: OktaGroupPolicyIdFilterType
  - The type of policy ID filter.
- values: list of System.Strings
  - The ID values to filter by (OR relationship between values).
- inclusionRule: OktaGroupFilterInclusionRule
  - Inclusion rule for the filter (REQUIRED for policy-based filters).
