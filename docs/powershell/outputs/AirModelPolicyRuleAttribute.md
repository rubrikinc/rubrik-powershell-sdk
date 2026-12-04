### AirModelPolicyRuleAttribute
Model attribute type to check against the policy rule.

- modelStatus: AirModelStatus
  - Model status for which this policy checks (used for DB storage).
- modelNames: AirPolicyStringList
  - List of model names for which this policy checks (used for pushdown).
Note: Models are uniquely identified by (name, group, external_id) tuple
in sessions, but for policy matching we use name only.
