### AgentCloudConnectionScopeTargetInput
The connections a policy applies to.

- mode: AgentCloudScopeMode
  - ONLY applies the policy to just these connections; ALL_EXCEPT to every
connection except these.
- ids: list of System.Strings
  - Connection IDs, 1 to 500. Leave the dimension out to apply the policy to
every connection.
