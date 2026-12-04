### AgentCloudPolicyFilter
Filter for policies. Set fields combine: a policy must match each. A list
left out or empty does not filter, except subscriptions, which defaults to
ADDED.

- ids: list of System.Strings
  - Policy IDs.
- statuses: list of AgentCloudPolicyStatuss
  - Statuses.
- enforcementTypes: list of AgentCloudPolicyEnforcementTypes
  - Enforcement types.
- severities: list of AgentCloudPolicySeveritys
  - Severities.
- sources: list of AgentCloudPolicySources
  - Sources.
- categories: list of System.Strings
  - Category names.
- frameworkNames: list of System.Strings
  - Names of compliance frameworks the policy maps to.
- packIds: list of System.Strings
  - IDs of packs that contain the policy.
- nameSearch: System.String
  - Case-insensitive substring of the policy name.
- names: list of System.Strings
  - Exact policy names, ignoring case.
- subscriptions: list of AgentCloudPolicyPackSubscriptions
  - Whether the policies come from packs the account has added. Empty means
ADDED; NOT_ADDED returns built-ins from packs the account has not added,
read-only.
