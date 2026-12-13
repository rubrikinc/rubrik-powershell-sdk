### AirConnectionPolicyRule
Policy rule that applies to the connection a request or session arrived
through. Valid only in the scope of a policy.

- operator: PolicyOperator
  - Operator to apply on the rules.
- shouldNegateOperator: System.Boolean
  - Whether to use the negated form of the operator in the check.
- attribute: AirConnectionPolicyRuleAttribute
  - Connection attribute to check against the policy rule.
