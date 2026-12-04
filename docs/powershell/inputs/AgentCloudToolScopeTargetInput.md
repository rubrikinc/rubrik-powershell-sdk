### AgentCloudToolScopeTargetInput
The tools a policy applies to.

- mode: AgentCloudScopeMode
  - ONLY applies the policy to just these tools; ALL_EXCEPT to every tool
except these.
- ids: list of System.Strings
  - Tool IDs as agentCloudTools returns them, 1 to 500. Leave the dimension
out to apply the policy to every tool.
