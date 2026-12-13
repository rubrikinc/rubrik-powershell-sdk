### CreateAgentCloudPoliciesReply
Create policies response.

- results: list of AgentCloudPolicyResults
  - One result per input item, in input order.
- isEnforcementPending: System.Boolean
  - Whether some saved policies are not enforced yet. They are saved and
their results succeed; enforcement picks them up at the next scheduled
sync, which can take up to a day. Do not create them again.
