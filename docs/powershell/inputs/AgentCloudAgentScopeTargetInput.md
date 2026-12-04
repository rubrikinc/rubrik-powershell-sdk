### AgentCloudAgentScopeTargetInput
The agents a policy applies to.

- mode: AgentCloudScopeMode
  - ONLY applies the policy to just these agents; ALL_EXCEPT to every agent
except these.
- ids: list of System.Strings
  - Agent IDs, 1 to 500. Leave the dimension out to apply the policy to every
agent.
