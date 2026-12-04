### AirAgentPolicyRuleAttribute
Agent attribute type to check against the policy rule.

- ids: AirPolicyStringList
  - List of agent IDs that this exception applies to.
- agentStatus: AirAgentStatus
  - Authorization status this rule checks for. A tool call matches when
its resolved agent has this status.
