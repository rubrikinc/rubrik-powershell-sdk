### AgentCloudPolicy
A policy.

- id: System.String
  - ID of the policy.
- name: System.String
  - Name of the policy.
- description: System.String
  - Description of the policy.
- source: AgentCloudPolicySource
  - Where the policy came from.
- status: AgentCloudPolicyStatus
  - Status of the policy.
- enforcementType: AgentCloudPolicyEnforcementType
  - What happens when the policy is violated.
- severity: AgentCloudPolicySeverity
  - Severity of the policy's alerts.
- categories: list of AgentCloudPolicyCategorys
  - Categories the policy belongs to.
- naturalLanguageRule: AgentCloudNaturalLanguageRule
  - The natural-language rule. Set for custom policies only.
- enforcedSurfaces: list of AgentCloudPolicySurfaces
  - Surfaces where a BLOCK or ASK policy acts; a MONITOR policy does not use
them. Independent of monitoredSurfaces: a surface in both is acted on and
also raises alerts. Never empty, so it can be written back as read.
- monitoredSurfaces: list of AgentCloudPolicySurfaces
  - Surfaces where the policy raises alerts, for every enforcement type.
Never empty, so it can be written back as read.
- scope: AgentCloudPolicyScope
  - Agents, tools and connections the policy applies to.
- lastUpdatedAt: DateTime
  - When the policy was last changed.
- isAddedToAccount: System.Boolean
  - False for a built-in policy from a pack the account has not added. Such a
policy is returned only by agentCloudPolicy and by agentCloudPolicies when
the filter asks for NOT_ADDED, and cannot be changed.
- frameworks: list of AgentCloudPolicyFrameworks
  - Compliance frameworks the policy maps to.
- packs: list of AgentCloudPolicyPackRefs
  - Packs added to the account that contain the policy. Empty for a built-in
policy from a pack the account has not added.
- activeViolationCount: System.Int32
  - Number of open violations.
- activeAlertCount: System.Int32
  - Number of open alerts.
- lastUpdatedBy: UserSummary
  - User who last changed the policy.
- doesProduceViolations: System.Boolean
  - Whether the policy can produce violations.
- rules: AirPolicyRules
  - The policy's stored rules.
- enforcementTypeAvailability: list of AgentCloudEnforcementTypeAvailabilitys
  - Whether each enforcement type can be set on the policy, with the reason
when it cannot, so a client can avoid a rejected update. One entry for each
of MONITOR, BLOCK, ASK_FALLBACK_TO_MONITOR and ASK_FALLBACK_TO_BLOCK.
- blockMessage: AgentCloudBlockMessage
  - The message shown to the user and the agent when the policy blocks or
asks. Not set when the policy uses the account's default message.
