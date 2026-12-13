### AgentCloudPolicyUpdateInput
Changes to a policy. A field left out keeps its value.

- policyId: System.String
  - ID of the policy.
- name: System.String
  - New name.
- description: System.String
  - New description. An empty string clears it.
- status: AgentCloudPolicyStatus
  - New status.
- enforcementType: AgentCloudPolicyEnforcementType
  - New enforcement type.
- severity: AgentCloudPolicySeverity
  - New severity.
- categories: AgentCloudCategoryListInput
  - New categories. An empty list clears them.
- naturalLanguageRule: AgentCloudNaturalLanguageRuleInput
  - New natural-language rule, replacing the whole rule.
- enforcedSurfaces: AgentCloudSurfaceListInput
  - New enforced surfaces, at least one. Listing all four covers every surface
there is today, not a surface added later.
- monitoredSurfaces: AgentCloudSurfaceListInput
  - New monitored surfaces, at least one. Listing all four covers every
surface there is today, not a surface added later.
- scope: AgentCloudPolicyScopeInput
  - New scope, replacing the whole scope. An empty scope applies the policy to
every agent, tool and connection.
- scopeEdit: AgentCloudPolicyScopeEditInput
  - Agents and tools to include in or exclude from the scope, applied to the
policy as stored, so concurrent edits all keep their IDs. The connections
the policy applies to are kept as stored. At most one of
scope and scopeEdit. Every item in a call that excludes must exclude the
same agents and tools; send different exclusions in separate calls.
- blockMessage: AgentCloudBlockMessageUpdateInput
  - New block message. Send it with no value to go back to the account's
default message.
