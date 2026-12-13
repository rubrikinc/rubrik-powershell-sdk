### AgentCloudPolicyCreateInput
A policy to create.

- name: System.String
  - Name of the policy, 1 to 255 characters.
- description: System.String
  - Description of the policy, at most 2,000 characters.
- status: AgentCloudPolicyStatus
  - Status of the policy.
- enforcementType: AgentCloudPolicyEnforcementType
  - What happens when the policy is violated.
- severity: AgentCloudPolicySeverity
  - Severity of the policy's alerts. Defaults to HIGH.
- categories: list of System.Strings
  - Category names, from allAgentCloudPolicyCategories.
- naturalLanguageRule: AgentCloudNaturalLanguageRuleInput
  - The natural-language rule.
- enforcedSurfaces: list of AgentCloudPolicySurfaces
  - Surfaces where a BLOCK or ASK policy acts. Left out, every surface there
is today; a surface added later is not included.
- monitoredSurfaces: list of AgentCloudPolicySurfaces
  - Surfaces where the policy raises alerts. Left out, every surface there is
today; a surface added later is not included.
- scope: AgentCloudPolicyScopeInput
  - Agents, tools and connections the policy applies to. Left out, it applies
to every agent, tool and connection.
- blockMessage: AgentCloudBlockMessageInput
  - The message shown to the user and the agent when the policy blocks or
asks. Left out, the policy uses the account's default message.
