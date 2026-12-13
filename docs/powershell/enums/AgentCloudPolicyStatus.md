### AgentCloudPolicyStatus
Status of a policy.

- ACTIVE - The policy is evaluated.
- INACTIVE - The policy is not evaluated.
- ARCHIVED - The policy was deleted and is no longer evaluated. Read only: returned only
by a get with shouldIncludeArchived, and rejected wherever a status is
sent.
