### AirMcpServerPolicyRule
Policy rule that targets MCP servers by configuration digest or server name.

- operator: PolicyOperator
  - Operator to apply on the rules.
- shouldNegateOperator: System.Boolean
  - Whether to use the negated form of the operator in the check.
- attribute: AirMcpServerPolicyRuleAttribute
  - MCP server attribute to check against the policy rule.
