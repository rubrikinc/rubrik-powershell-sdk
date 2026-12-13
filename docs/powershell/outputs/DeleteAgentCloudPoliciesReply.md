### DeleteAgentCloudPoliciesReply
Delete policies response.

- results: list of AgentCloudPolicyResults
  - One result per input item, in input order.
- isEnforcementPending: System.Boolean
  - Whether some deleted policies may still be enforced. They are deleted and
their results succeed; enforcement stops at the next scheduled sync, which
can take up to a day.
