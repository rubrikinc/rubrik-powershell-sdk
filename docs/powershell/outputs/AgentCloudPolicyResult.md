### AgentCloudPolicyResult
Outcome of one item in a batch.

- index: System.Int32
  - Position of the item in the request.
- policyId: System.String
  - ID of the policy. Not set for a create that failed.
- isSuccessful: System.Boolean
  - Whether the item succeeded.
- errorMessage: System.String
  - Why the item failed, for people to read. Set only for a failed item. The
text may change; branch on errorType rather than parsing it.
- errorType: AgentCloudPolicyErrorType
  - Kind of failure. Set only for a failed item.
- policy: AgentCloudPolicy
  - The policy as saved. Set for a create or update that succeeded.
