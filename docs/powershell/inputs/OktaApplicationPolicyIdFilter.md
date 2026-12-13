### OktaApplicationPolicyIdFilter
Policy-based ID filter for Applications (POLICY_ID).

- type: OktaApplicationPolicyIdFilterType
  - The type of policy ID filter.
- values: list of System.Strings
  - The ID values to filter by (OR relationship between values).
- inclusionRule: OktaApplicationFilterInclusionRule
  - Inclusion rule for the filter (REQUIRED for policy-based filters).
