### UpdateAgentCloudPoliciesReply
Update policies response.

- results: list of AgentCloudPolicyResults
  - One result per input item, in input order.
- dismissedAlertCount: System.Int32
  - Open alerts the call's exclusions dismissed. A dismissal that fails is not
retried, so the count can be lower than what the exclusions made moot.
- dismissedViolationCount: System.Int32
  - Open violations the call's exclusions dismissed. A dismissal that fails is
not retried, so the count can be lower than what the exclusions made moot.
- isEnforcementPending: System.Boolean
  - Whether some saved changes are not enforced yet. They are saved and their
results succeed; enforcement picks them up at the next scheduled sync,
which can take up to a day.
