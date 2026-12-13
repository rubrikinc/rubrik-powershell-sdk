### UpdateAgentCloudPoliciesInput
Update policies request.

- policies: list of AgentCloudPolicyUpdateInputs
  - The changes, 1 to 100.
- shouldDismissMatchingAlerts: System.Boolean
  - Whether a scopeEdit that excludes agents or tools also dismisses the open
alerts and violations the exclusion makes moot. Defaults to true; false
keeps them open, for example while they are under investigation.
