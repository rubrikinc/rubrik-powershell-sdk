### AirPolicyRuleType
Policy rule type to apply when validating a policy.

- toolRule: AirToolPolicyRule
  - Policy rule that applies to tools.
- nlPolicyRule: AirNLPolicyRule
  - Policy rule that uses natural language policy evaluation.
- evaluationCodeRule: AirEvaluationCodePolicyRule
  - Policy rule that uses an evaluation code block.
- modelRule: AirModelPolicyRule
  - Policy rule that applies to models.
- agentRule: AirAgentPolicyRule
  - Policy rule that applies to agents.
- mcpServerRule: AirMcpServerPolicyRule
  - Policy rule that targets MCP servers by content digest and/or name.
- connectionRule: AirConnectionPolicyRule
  - Policy rule that applies to the connection a request or session
arrived through.
